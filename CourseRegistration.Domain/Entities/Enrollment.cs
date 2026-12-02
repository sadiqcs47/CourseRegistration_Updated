
namespace CourseRegistration.Domain.Entities;

public class Enrollment
{
    public Guid Id { get; private set; }

    public Guid CourseOfferingId { get; private set; }

    public string StudentId { get; private set; }

    public DateTimeOffset EnrolledAt { get; private set; }

    public Enrollment(Guid courseOfferingId, string studentId)
    {
        if (courseOfferingId == Guid.Empty)
            throw new ArgumentException("Course offering ID is required.");

        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("Student ID is required.");

        Id = Guid.NewGuid();
        CourseOfferingId = courseOfferingId;
        StudentId = studentId;
        EnrolledAt = DateTimeOffset.UtcNow;
    }
}
