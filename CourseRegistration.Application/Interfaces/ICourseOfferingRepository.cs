
using CourseRegistration.Domain.Entities;

namespace CourseRegistration.Application.Interfaces;

public interface ICourseOfferingRepository
{
    // Retrieve the course offering.
    CourseOffering? GetOffering(Guid courseOfferingId);

    // Retrieve all enrolled learners.
    IReadOnlyList<Enrollment> GetEnrollments(Guid courseOfferingId);

    // Retrieve all waitlisted learners.
    IReadOnlyList<WaitlistEntry> GetWaitlist(Guid courseOfferingId);

    // Add a learner to enrollment.
    void AddEnrollment(Enrollment enrollment);

    // Remove a learner from enrollment.
    bool RemoveEnrollment(Guid courseOfferingId, string studentId);

    // Add a learner to the waitlist.
    void AddWaitlistEntry(WaitlistEntry entry);

    // Remove a learner from the waitlist.
    bool RemoveWaitlistEntry(Guid courseOfferingId, string studentId);

    // Generate the next FIFO queue number.
    long GetNextQueueNumber(Guid courseOfferingId);

    // Execute a complete registration operation atomically.
    T ExecuteAtomically<T>(
        Guid courseOfferingId,
        Func<T> operation);
}
