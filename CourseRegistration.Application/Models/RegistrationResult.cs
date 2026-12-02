
namespace CourseRegistration.Application.Models;

public enum RegistrationStatus
{
    Enrolled,
    Waitlisted,
    AlreadyEnrolled,
    AlreadyWaitlisted,
    PrerequisiteNotMet,
    OfferingNotFound,
    Dropped,
    NotEnrolled,
    InvalidRequest
}




public sealed record RegistrationResult(
    RegistrationStatus Status,
    string Message)
{
    public bool IsSuccess =>
        Status == RegistrationStatus.Enrolled ||
        Status == RegistrationStatus.Waitlisted ||
        Status == RegistrationStatus.Dropped;
}
