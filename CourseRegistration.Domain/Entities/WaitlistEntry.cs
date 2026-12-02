
namespace CourseRegistration.Domain.Entities;

public class WaitlistEntry
{
    public Guid Id { get; private set; }

    public Guid CourseOfferingId { get; private set; }

    public string StudentId { get; private set; }

    public long QueueNumber { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public WaitlistEntry(
        Guid courseOfferingId,
        string studentId,
        long queueNumber)
    {
        if (courseOfferingId == Guid.Empty)
            throw new ArgumentException("Course offering ID is required.");

        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("Student ID is required.");

        if (queueNumber <= 0)
            throw new ArgumentException("Queue number must be positive.");

        Id = Guid.NewGuid();
        CourseOfferingId = courseOfferingId;
        StudentId = studentId;
        QueueNumber = queueNumber;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
