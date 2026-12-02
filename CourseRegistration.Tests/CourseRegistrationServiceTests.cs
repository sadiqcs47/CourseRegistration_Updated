
using CourseRegistration.Application.Models;
using CourseRegistration.Application.Services;
using CourseRegistration.Domain.Entities;
using CourseRegistration.Infrastructure.Repositories;
using CourseRegistration.Infrastructure.Services;

namespace CourseRegistration.Tests;

public class CourseRegistrationServiceTests
{
    private readonly InMemoryCourseOfferingRepository _repository;
    private readonly InMemoryPrerequisiteValidator _validator;
    private readonly CourseRegistrationService _service;

    private readonly Guid _offeringId;

    public CourseRegistrationServiceTests()
    {
        _repository = new InMemoryCourseOfferingRepository();

        _validator = new InMemoryPrerequisiteValidator(
            new[]
            {
                "STU001",
                "STU002",
                "STU003",
                "STU004",
                "STU005"
            });

        _service = new CourseRegistrationService(
            _repository,
            _validator);

        var offering = new CourseOffering(
            "Advanced C#",
            capacity: 2);

        _offeringId = offering.Id;

        _repository.AddOffering(offering);
    }

    // Test 1: Enrollment when capacity is available.
    [Fact]
    public void Enroll_WhenSeatAvailable_ShouldEnrollStudent()
    {
        var result = _service.Enroll(_offeringId, "STU001");

        Assert.Equal(
            RegistrationStatus.Enrolled,
            result.Status);

        Assert.Single(
            _repository.GetEnrollments(_offeringId));
    }

    // Test 2: Full course should add eligible student to waitlist.
    [Fact]
    public void Enroll_WhenCourseIsFull_ShouldAddToWaitlist()
    {
        _service.Enroll(_offeringId, "STU001");
        _service.Enroll(_offeringId, "STU002");

        var result = _service.Enroll(
            _offeringId, "STU003");

        Assert.Equal(
            RegistrationStatus.Waitlisted,
            result.Status);

        Assert.Equal(
            2,
            _repository.GetEnrollments(_offeringId).Count);

        Assert.Single(
            _repository.GetWaitlist(_offeringId));
    }

    // Test 3: Duplicate enrollment should not create another record.
    [Fact]
    public void Enroll_WhenStudentAlreadyEnrolled_ShouldRejectDuplicate()
    {
        _service.Enroll(_offeringId, "STU001");

        var result = _service.Enroll(
            _offeringId, "STU001");

        Assert.Equal(
            RegistrationStatus.AlreadyEnrolled,
            result.Status);

        Assert.Single(
            _repository.GetEnrollments(_offeringId));
    }

    // Test 4: Duplicate waitlist request should not create another entry.
    [Fact]
    public void Enroll_WhenStudentAlreadyWaitlisted_ShouldRejectDuplicate()
    {
        _service.Enroll(_offeringId, "STU001");
        _service.Enroll(_offeringId, "STU002");

        _service.Enroll(_offeringId, "STU003");

        var result = _service.Enroll(
            _offeringId, "STU003");

        Assert.Equal(
            RegistrationStatus.AlreadyWaitlisted,
            result.Status);

        Assert.Single(
            _repository.GetWaitlist(_offeringId));
    }

    // Test 5: Student without prerequisite cannot enroll or waitlist.
    [Fact]
    public void Enroll_WhenPrerequisiteNotMet_ShouldRejectStudent()
    {
        var result = _service.Enroll(
            _offeringId, "STU999");

        Assert.Equal(
            RegistrationStatus.PrerequisiteNotMet,
            result.Status);

        Assert.Empty(
            _repository.GetEnrollments(_offeringId));

        Assert.Empty(
            _repository.GetWaitlist(_offeringId));
    }

    // Test 6: Dropping should promote the earliest eligible student.
    [Fact]
    public void Drop_WhenStudentDrops_ShouldPromoteFirstWaitlistedStudent()
    {
        _service.Enroll(_offeringId, "STU001");
        _service.Enroll(_offeringId, "STU002");

        _service.Enroll(_offeringId, "STU003");
        _service.Enroll(_offeringId, "STU004");

        var result = _service.Drop(
            _offeringId, "STU001");

        var enrollments =
            _repository.GetEnrollments(_offeringId);

        var waitlist =
            _repository.GetWaitlist(_offeringId);

        Assert.Equal(
            RegistrationStatus.Dropped,
            result.Status);

        Assert.Contains(
            enrollments,
            e => e.StudentId == "STU003");

        Assert.DoesNotContain(
            waitlist,
            w => w.StudentId == "STU003");

        Assert.Contains(
            waitlist,
            w => w.StudentId == "STU004");

        Assert.Equal(2, enrollments.Count);
    }

    // Test 7: Ineligible student is skipped but retained on waitlist.
    [Fact]
    public void Drop_WhenFirstWaitlistedStudentIsIneligible_ShouldSkipAndRetain()
    {
        _service.Enroll(_offeringId, "STU001");
        _service.Enroll(_offeringId, "STU002");

        // Seed waitlist entries to simulate eligibility changing
        // after the students originally joined the waitlist.
        _repository.ExecuteAtomically(_offeringId, () =>
        {
            _repository.AddWaitlistEntry(
                new WaitlistEntry(
                    _offeringId, "STU999", 1));

            _repository.AddWaitlistEntry(
                new WaitlistEntry(
                    _offeringId, "STU003", 2));

            return true;
        });

        _service.Drop(_offeringId, "STU001");

        var enrollments =
            _repository.GetEnrollments(_offeringId);

        var waitlist =
            _repository.GetWaitlist(_offeringId);

        Assert.Contains(
            enrollments,
            e => e.StudentId == "STU003");

        Assert.Contains(
            waitlist,
            w => w.StudentId == "STU999");

        Assert.DoesNotContain(
            waitlist,
            w => w.StudentId == "STU003");
    }

    // Test 8: Invalid course ID should return a clear result.
    [Fact]
    public void Enroll_WhenCourseIdIsEmpty_ShouldReturnInvalidRequest()
    {
        var result = _service.Enroll(
            Guid.Empty, "STU001");

        Assert.Equal(
            RegistrationStatus.InvalidRequest,
            result.Status);
    }

    // Test 9: Dropping a student who is not enrolled.
    [Fact]
    public void Drop_WhenStudentIsNotEnrolled_ShouldReturnNotEnrolled()
    {
        var result = _service.Drop(
            _offeringId, "STU001");

        Assert.Equal(
            RegistrationStatus.NotEnrolled,
            result.Status);
    }

    // Test 10: Repeated drop should not corrupt course state.
    [Fact]
    public void Drop_WhenCalledTwice_ShouldOnlyDropOnce()
    {
        _service.Enroll(_offeringId, "STU001");

        var firstResult = _service.Drop(
            _offeringId, "STU001");

        var secondResult = _service.Drop(
            _offeringId, "STU001");

        Assert.Equal(
            RegistrationStatus.Dropped,
            firstResult.Status);

        Assert.Equal(
            RegistrationStatus.NotEnrolled,
            secondResult.Status);

        Assert.Empty(
            _repository.GetEnrollments(_offeringId));
    }
}
