
using CourseRegistration.Api.Models;
using CourseRegistration.Application.Models;
using CourseRegistration.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistration.Api.Controllers;

[ApiController]
[Route("api/course-registration")]
public class CourseRegistrationController : ControllerBase
{
    private readonly CourseRegistrationService _service;

    public CourseRegistrationController(
        CourseRegistrationService service)
    {
        _service = service;
    }

    [HttpPost("enroll")]
    public IActionResult Enroll(
        [FromBody] RegistrationRequest request)
    {
        var result = _service.Enroll(
            request.CourseOfferingId,
            request.StudentId);

        return MapResult(result);
    }

    [HttpPost("drop")]
    public IActionResult Drop(
        [FromBody] RegistrationRequest request)
    {
        var result = _service.Drop(
            request.CourseOfferingId,
            request.StudentId);

        return MapResult(result);
    }

    private IActionResult MapResult(RegistrationResult result)
    {
        return result.Status switch
        {
            RegistrationStatus.Enrolled =>
                Ok(result),

            RegistrationStatus.Waitlisted =>
                Ok(result),

            RegistrationStatus.Dropped =>
                Ok(result),

            RegistrationStatus.OfferingNotFound =>
                NotFound(result),

            RegistrationStatus.InvalidRequest =>
                BadRequest(result),

            RegistrationStatus.PrerequisiteNotMet =>
                BadRequest(result),

            RegistrationStatus.AlreadyEnrolled =>
                Conflict(result),

            RegistrationStatus.AlreadyWaitlisted =>
                Conflict(result),

            RegistrationStatus.NotEnrolled =>
                NotFound(result),

            _ => BadRequest(result)
        };
    }
}
