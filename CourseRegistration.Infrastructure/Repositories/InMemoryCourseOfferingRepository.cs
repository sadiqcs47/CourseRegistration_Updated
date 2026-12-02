
using System.Collections.Concurrent;
using CourseRegistration.Application.Interfaces;
using CourseRegistration.Domain.Entities;

namespace CourseRegistration.Infrastructure.Repositories;

public class InMemoryCourseOfferingRepository
    : ICourseOfferingRepository
{
    private readonly ConcurrentDictionary<Guid, OfferingState>
        _offerings = new();

    // Used to execute all changes for one offering atomically.
    private sealed class OfferingState
    {
        public CourseOffering Offering { get; }

        public List<Enrollment> Enrollments { get; } = new();

        public List<WaitlistEntry> Waitlist { get; } = new();

        public SemaphoreSlim Lock { get; } = new(1, 1);

        public OfferingState(CourseOffering offering)
        {
            Offering = offering;
        }
    }

    // Add an offering when initializing the application.
    public void AddOffering(CourseOffering offering)
    {
        if (!_offerings.TryAdd(
                offering.Id,
                new OfferingState(offering)))
        {
            throw new InvalidOperationException(
                "Course offering already exists.");
        }
    }

    public CourseOffering? GetOffering(Guid courseOfferingId)
    {
        return _offerings.TryGetValue(
            courseOfferingId, out var state)
            ? state.Offering
            : null;
    }

    public IReadOnlyList<Enrollment> GetEnrollments(
        Guid courseOfferingId)
    {
        return GetState(courseOfferingId)
            .Enrollments.ToList();
    }

    public IReadOnlyList<WaitlistEntry> GetWaitlist(
        Guid courseOfferingId)
    {
        return GetState(courseOfferingId)
            .Waitlist.ToList();
    }

    public void AddEnrollment(Enrollment enrollment)
    {
        var state = GetState(enrollment.CourseOfferingId);

        state.Enrollments.Add(enrollment);
    }

    public bool RemoveEnrollment(
        Guid courseOfferingId,
        string studentId)
    {
        var state = GetState(courseOfferingId);

        var enrollment = state.Enrollments.FirstOrDefault(
            e => e.StudentId == studentId);

        if (enrollment == null)
            return false;

        state.Enrollments.Remove(enrollment);

        return true;
    }

    public void AddWaitlistEntry(WaitlistEntry entry)
    {
        var state = GetState(entry.CourseOfferingId);

        state.Waitlist.Add(entry);
    }

    public bool RemoveWaitlistEntry(
        Guid courseOfferingId,
        string studentId)
    {
        var state = GetState(courseOfferingId);

        var entry = state.Waitlist.FirstOrDefault(
            w => w.StudentId == studentId);

        if (entry == null)
            return false;

        state.Waitlist.Remove(entry);

        return true;
    }

    public long GetNextQueueNumber(Guid courseOfferingId)
    {
        var state = GetState(courseOfferingId);

        return state.Waitlist.Count == 0
            ? 1
            : state.Waitlist.Max(w => w.QueueNumber) + 1;
    }

    public T ExecuteAtomically<T>(
        Guid courseOfferingId,
        Func<T> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        // If the offering doesn't exist, let the service
        // return its normal OfferingNotFound result.
        if (!_offerings.TryGetValue(
                courseOfferingId, out var state))
        {
            return operation();
        }

        state.Lock.Wait();

        try
        {
            return operation();
        }
        finally
        {
            state.Lock.Release();
        }
    }

    private OfferingState GetState(Guid courseOfferingId)
    {
        if (!_offerings.TryGetValue(
                courseOfferingId, out var state))
        {
            throw new InvalidOperationException(
                "Course offering not found.");
        }

        return state;
    }
}
