
# AI Usage Report
## Course Registration and FIFO Waitlist Assessment

### 1. AI Tool Used

Tool: ChatGPT

Purpose: Requirements analysis, design discussion, implementation guidance, and test scenario identification.

### 2. Activity 1 — Requirements Analysis

**Prompt summary:**

Analyze the course-registration assessment requirements. Identify business invariants, edge cases, concurrency risks, assumptions, and test scenarios. Do not generate implementation code.

**AI response summary:**

- Identified course capacity and duplicate-enrollment invariants.
- Identified prerequisite validation requirements.
- Explained FIFO waitlist promotion.
- Recommended a consistent policy for ineligible waitlisted students.
- Identified concurrency scenarios.
- Suggested focused automated test cases.

**Engineering decisions:**

Accepted:
- Capacity must never be exceeded.
- Duplicate enrollment and waitlist entries must be prevented.
- Only eligible students can enroll or join the waitlist.
- Ineligible waitlisted students are skipped but retained.
- FIFO ordering must be maintained.

**Verification:**

Requirements and assumptions were reviewed against the assessment document.

### 3. Activity 2 — Domain and Application Design

**AI contribution:**

Suggested domain entities, application interfaces, registration result models, and separation of responsibilities.

**Decisions accepted:**

- CourseOffering, Enrollment and WaitlistEntry entities.
- Repository abstraction.
- Prerequisite validator abstraction.
- RegistrationStatus enum and RegistrationResult record.
- Application service for business rules.

**Files affected:**

- Domain/Entities/CourseOffering.cs
- Domain/Entities/Enrollment.cs
- Domain/Entities/WaitlistEntry.cs
- Application/Interfaces/ICourseOfferingRepository.cs
- Application/Interfaces/IPrerequisiteValidator.cs
- Application/Models/RegistrationResult.cs

**Verification:**

[Record actual build and code-review evidence.]

### 4. Activity 3 — Registration Service

**AI contribution:**

Suggested enrollment, drop, duplicate prevention, prerequisite checking and FIFO promotion logic.

**Decisions accepted:**

- Atomic operation boundary for state changes.
- Prerequisite validation before enrollment or waitlisting.
- FIFO promotion based on queue number.
- Skip and retain policy for ineligible waitlisted students.

**Files affected:**

- Application/Services/CourseRegistrationService.cs

**Verification:**

[Record actual build and test evidence.]

### 5. Activity 4 — Infrastructure

**AI contribution:**

Suggested an in-memory repository, per-offering synchronization, and prerequisite validation.

**Decisions accepted:**

- ConcurrentDictionary for offering state lookup.
- SemaphoreSlim for per-offering synchronization.
- In-memory prerequisite validator.

**Files affected:**

- Infrastructure/Repositories/InMemoryCourseOfferingRepository.cs
- Infrastructure/Services/InMemoryPrerequisiteValidator.cs

**Verification:**

[Record actual build and test evidence.]

### 6. Activity 5 — Automated Testing

**AI contribution:**

Suggested business-rule and concurrency test scenarios.

**Decisions accepted:**

- Available and full capacity tests.
- Duplicate request tests.
- Prerequisite failure test.
- FIFO promotion test.
- Ineligible student skip-and-retain test.
- Invalid and repeated drop tests.
- Concurrent enrollment tests.

**Files affected:**

- Tests/CourseRegistrationServiceTests.cs
- Tests/CourseRegistrationConcurrencyTests.cs

**Verification:**

Test command: dotnet test

Actual result:
[Enter passed count, failed count and skipped count.]

### 7. Activity 6 — API Integration

**AI contribution:**

Suggested dependency injection configuration, request DTOs, controller endpoints and Swagger setup.

**Decisions accepted:**

- ASP.NET Core controller.
- Constructor injection.
- Shared singleton in-memory repository.
- Scoped registration service.
- Enrollment and drop endpoints.

**Files affected:**

- Api/Program.cs
- Api/Models/RegistrationRequest.cs
- Api/Controllers/CourseRegistrationController.cs

**Verification:**

[Record actual Swagger and API request results.]

### 8. Independent Review

AI suggestions were treated as implementation guidance rather than automatically accepted output.

The implementation was reviewed against:
- Assessment acceptance criteria.
- Capacity and duplicate-registration invariants.
- FIFO promotion assumptions.
- Prerequisite eligibility behavior.
- Concurrency requirements.

Any changes, rejected suggestions, or discovered issues should be recorded accurately here.

### 9. Summary

AI was used as an engineering assistant for requirement analysis, design, implementation guidance and test planning.

The candidate reviewed the proposed design and used local builds, automated tests and API execution to verify the resulting implementation.

Final verification evidence must reflect the actual results obtained.
