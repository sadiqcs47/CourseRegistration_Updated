
namespace CourseRegistration.Domain.Entities;

public class CourseOffering
{
    public Guid Id { get; private set; }

    public string CourseName { get; private set; }

    public int Capacity { get; private set; }

    public CourseOffering(string courseName, int capacity)
    {
        if (string.IsNullOrWhiteSpace(courseName))
            throw new ArgumentException("Course name is required.");

        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.");

        Id = Guid.NewGuid();
        CourseName = courseName;
        Capacity = capacity;
    }
}
