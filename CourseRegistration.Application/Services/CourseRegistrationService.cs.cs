
using CourseRegistration.Application.Interfaces;
using CourseRegistration.Application.Models;
using CourseRegistration.Domain.Entities;

namespace CourseRegistration.Application.Services;

public class CourseRegistrationService
{
    private readonly ICourseOfferingRepository _repository;
    private readonly IPrerequisiteValidator _prerequisiteValidator;

    public CourseRegistrationService(
        ICourseOfferingRepository repository,
        IPrerequisiteValidator prerequisiteValidator)
    {
        _repository = repository;
        _prerequisiteValidator = prerequisiteValidator;
    }


    public RegistrationResult Enroll(
        Guid courseOfferingId,
        string studentId)
    {
        if (courseOfferingId == Guid.Empty ||
            string.IsNullOrWhiteSpace(studentId))
        {
            return new RegistrationResult(
                RegistrationStatus.InvalidRequest,
                "Invalid course offering ID or student ID.");
        }

        return _repository.ExecuteAtomically(courseOfferingId, () =>
        {
            var offering = _repository.GetOffering(courseOfferingId);

            if (offering == null)
            {
                return new RegistrationResult(
                    RegistrationStatus.OfferingNotFound,
                    "Course offering not found.");
            }

            var enrollments = _repository.GetEnrollments(courseOfferingId);

            // Prevent duplicate enrollment.
            if (enrollments.Any(e => e.StudentId == studentId))
            {
                return new RegistrationResult(
                    RegistrationStatus.AlreadyEnrolled,
                    "Student is already enrolled.");
            }

            // Check prerequisites.
            if (!_prerequisiteValidator.HasMetPrerequisites(
                    studentId, courseOfferingId))
            {
                return new RegistrationResult(
                    RegistrationStatus.PrerequisiteNotMet,
                    "Student has not met the prerequisites.");
            }

            var waitlist = _repository.GetWaitlist(courseOfferingId);

            var existingWaitlistEntry = waitlist
                .FirstOrDefault(w => w.StudentId == studentId);

            // If the course is full, add the student to the waitlist.
            if (enrollments.Count >= offering.Capacity)
            {
                if (existingWaitlistEntry != null)
                {
                    return new RegistrationResult(
                        RegistrationStatus.AlreadyWaitlisted,
                        "Student is already on the waitlist.");
                }

                var entry = new WaitlistEntry(
                    courseOfferingId,
                    studentId,
                    _repository.GetNextQueueNumber(courseOfferingId));

                _repository.AddWaitlistEntry(entry);

                return new RegistrationResult(
                    RegistrationStatus.Waitlisted,
                    "Student added to the waitlist.");
            }

            // Remove an old waitlist entry if the student is now enrolling.
            if (existingWaitlistEntry != null)
            {
                _repository.RemoveWaitlistEntry(courseOfferingId, studentId);
            }

            _repository.AddEnrollment(
                new Enrollment(courseOfferingId, studentId));

            return new RegistrationResult(
                RegistrationStatus.Enrolled,
                "Student enrolled successfully.");
        });
    }


    public RegistrationResult Drop(
        Guid courseOfferingId,
        string studentId)
    {
        if (courseOfferingId == Guid.Empty ||
            string.IsNullOrWhiteSpace(studentId))
        {
            return new RegistrationResult(
                RegistrationStatus.InvalidRequest,
                "Invalid course offering ID or student ID.");
        }

        return _repository.ExecuteAtomically(courseOfferingId, () =>
        {
            var offering = _repository.GetOffering(courseOfferingId);

            if (offering == null)
            {
                return new RegistrationResult(
                    RegistrationStatus.OfferingNotFound,
                    "Course offering not found.");
            }

            // Remove the enrolled student.
            var removed = _repository.RemoveEnrollment(
                courseOfferingId, studentId);

            if (!removed)
            {
                return new RegistrationResult(
                    RegistrationStatus.NotEnrolled,
                    "Student is not enrolled in this course.");
            }

            // A seat is now available. Try to promote someone.
            var promotedStudent = PromoteNextEligibleStudent(courseOfferingId);

            if (promotedStudent != null)
            {
                return new RegistrationResult(
                    RegistrationStatus.Dropped,
                    $"Student dropped successfully. {promotedStudent} was promoted.");
            }

            return new RegistrationResult(
                RegistrationStatus.Dropped,
                "Student dropped successfully. No eligible waitlisted student found.");
        });
    }



    private string? PromoteNextEligibleStudent(Guid courseOfferingId)
    {
        var waitlist = _repository
            .GetWaitlist(courseOfferingId)
            .OrderBy(w => w.QueueNumber)
            .ToList();

        foreach (var entry in waitlist)
        {
            // Skip ineligible students, but retain their waitlist entry.
            if (!_prerequisiteValidator.HasMetPrerequisites(
                    entry.StudentId, courseOfferingId))
            {
                continue;
            }

            // Promote the first eligible student.
            _repository.AddEnrollment(
                new Enrollment(courseOfferingId, entry.StudentId));

            _repository.RemoveWaitlistEntry(
                courseOfferingId, entry.StudentId);

            return entry.StudentId;
        }

        return null;
    }


}

