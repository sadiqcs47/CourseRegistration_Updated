
namespace CourseRegistration.Application.Interfaces;

public interface IPrerequisiteValidator
{
    bool HasMetPrerequisites(
        string studentId,
        Guid courseOfferingId);
}
