
using System.Collections.Concurrent;
using CourseRegistration.Application.Interfaces;

namespace CourseRegistration.Infrastructure.Services;

public class InMemoryPrerequisiteValidator
    : IPrerequisiteValidator
{
    private readonly ConcurrentDictionary<string, byte>
        _eligibleStudents = new(
            StringComparer.OrdinalIgnoreCase);

    public InMemoryPrerequisiteValidator(
        IEnumerable<string>? eligibleStudentIds = null)
    {
        if (eligibleStudentIds == null)
            return;

        foreach (var studentId in eligibleStudentIds)
        {
            AddEligibleStudent(studentId);
        }
    }

    public void AddEligibleStudent(string studentId)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException(
                "Student ID is required.");

        _eligibleStudents.TryAdd(studentId, 0);
    }

    public bool HasMetPrerequisites(
        string studentId,
        Guid courseOfferingId)
    {
        return !string.IsNullOrWhiteSpace(studentId)
            && _eligibleStudents.ContainsKey(studentId);
    }
}
