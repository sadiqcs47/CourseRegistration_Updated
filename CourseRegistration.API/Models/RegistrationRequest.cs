
namespace CourseRegistration.Api.Models;

public sealed record RegistrationRequest(
    Guid CourseOfferingId,
    string StudentId);
