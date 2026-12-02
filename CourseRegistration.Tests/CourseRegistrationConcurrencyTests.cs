
using CourseRegistration.Application.Models;
using CourseRegistration.Application.Services;
using CourseRegistration.Domain.Entities;
using CourseRegistration.Infrastructure.Repositories;
using CourseRegistration.Infrastructure.Services;

namespace CourseRegistration.Tests;

public class CourseRegistrationConcurrencyTests
{
    [Fact]
    public async Task ConcurrentEnrollments_ShouldNeverExceedCapacity()
    {
        var repository = new InMemoryCourseOfferingRepository();

        var validator = new InMemoryPrerequisiteValidator(
            Enumerable.Range(1, 10)
                .Select(i => $"STU{i:000}"));

        var service = new CourseRegistrationService(
            repository, validator);

        var offering = new CourseOffering(
            "Advanced C#", capacity: 2);

        repository.AddOffering(offering);

        var tasks = Enumerable.Range(1, 10)
            .Select(i => Task.Run(() =>
                service.Enroll(
                    offering.Id,
                    $"STU{i:000}")));

        var results = await Task.WhenAll(tasks);

        var enrollments =
            repository.GetEnrollments(offering.Id);

        var waitlist =
            repository.GetWaitlist(offering.Id);

        Assert.Equal(2, enrollments.Count);
        Assert.Equal(8, waitlist.Count);

        Assert.All(results, result =>
            Assert.Contains(
                result.Status,
                new[]
                {
                    RegistrationStatus.Enrolled,
                    RegistrationStatus.Waitlisted
                }));
    }

    [Fact]
    public async Task ConcurrentDuplicateRequests_ShouldEnrollStudentOnlyOnce()
    {
        var repository = new InMemoryCourseOfferingRepository();

        var validator = new InMemoryPrerequisiteValidator(
            new[] { "STU001" });

        var service = new CourseRegistrationService(
            repository, validator);

        var offering = new CourseOffering(
            "Advanced C#", capacity: 2);

        repository.AddOffering(offering);

        var tasks = Enumerable.Range(1, 10)
            .Select(_ => Task.Run(() =>
                service.Enroll(
                    offering.Id, "STU001")));

        await Task.WhenAll(tasks);

        var enrollments =
            repository.GetEnrollments(offering.Id);

        Assert.Single(enrollments);
    }
}
