
# Course Registration and FIFO Waitlist
## Design Specification

### 1. Objective

Implement a bounded course-registration feature supporting:

- Student enrollment.
- Course capacity validation.
- Prerequisite validation.
- FIFO waitlist management.
- Student drop.
- Automatic promotion of the next eligible waitlisted student.

The implementation uses .NET 8, C#, ASP.NET Core Web API and an in-memory repository.

### 2. Solution Architecture

The solution follows a layered architecture.

| Project | Responsibility |
|---|---|
| CourseRegistration.Domain | Domain entities |
| CourseRegistration.Application | Business logic, interfaces and result models |
| CourseRegistration.Infrastructure | In-memory repository and prerequisite validation |
| CourseRegistration.Api | HTTP endpoints and dependency injection |
| CourseRegistration.Tests | Unit and concurrency tests |

### 3. Domain Entities

#### CourseOffering
Represents a course offering.

Properties:
- Id
- CourseName
- Capacity

#### Enrollment
Represents an enrolled student.

Properties:
- Id
- CourseOfferingId
- StudentId
- EnrolledAt

#### WaitlistEntry
Represents a student waiting for a seat.

Properties:
- Id
- CourseOfferingId
- StudentId
- QueueNumber
- CreatedAt

### 4. Business Rules and Assumptions

1. A student can enroll only once in the same course offering.
2. Course capacity must be greater than zero.
3. Only eligible students can enroll or join the waitlist.
4. A student cannot be both enrolled and waitlisted in the same offering.
5. When seats are available, eligible students are enrolled immediately.
6. When the course is full, eligible students are added to the waitlist.
7. Waitlist promotion follows ascending queue number (FIFO).
8. If a waitlisted student's prerequisite is no longer satisfied, that student is skipped but retained on the waitlist.
9. The skipped student's eligibility is checked again during a future promotion attempt.
10. Repeated or invalid drops return a clear result without removing additional enrollment records.

### 5. Important Invariants

- Enrolled student count must never exceed course capacity.
- A student must not have duplicate enrollment records.
- A student must not have duplicate waitlist entries.
- A student must not be enrolled and waitlisted simultaneously.
- Waitlist promotion must follow FIFO ordering among eligible students.

### 6. Enrollment Workflow

1. Validate the request.
2. Retrieve the course offering.
3. Check whether the student is already enrolled.
4. Validate prerequisites.
5. Check available capacity.
6. If capacity is available, create an enrollment.
7. Otherwise, add the eligible student to the waitlist.
8. Return a clear registration result.

### 7. Drop and Promotion Workflow

1. Validate the request.
2. Retrieve the course offering.
3. Remove the enrolled student.
4. Retrieve waitlist entries in ascending queue order.
5. Check prerequisite eligibility for each student.
6. Skip ineligible students without removing their entries.
7. Promote the first eligible student.
8. Remove the promoted student from the waitlist.

### 8. API Design

Base route: /api/course-registration

| Method | Endpoint | Description |
|---|---|---|
| POST | /enroll | Enroll or waitlist a student |
| POST | /drop | Drop a student and attempt promotion |

Request fields:
- CourseOfferingId
- StudentId

The API returns registration status and a descriptive message.

### 9. Concurrency Strategy

The in-memory repository uses:

- ConcurrentDictionary for offering state lookup.
- A separate SemaphoreSlim lock for each course offering.
- ExecuteAtomically to serialize complete enrollment and drop operations.

The entire business operation executes within the same offering lock.

This prevents concurrent requests handled through the same repository instance from exceeding course capacity or promoting multiple students into the same seat.

The current approach protects a single application process and is not a distributed locking mechanism.

### 10. Persistence Strategy

The solution uses in-memory storage.

Advantages:
- Simple implementation.
- No database setup required.
- Suitable for the bounded assessment prototype.

Limitations:
- Data is lost when the application restarts.
- Multiple application instances do not share state.

### 11. Testing Strategy

Automated tests cover:

- Enrollment when seats are available.
- Waitlist behavior when the course is full.
- Duplicate enrollment.
- Duplicate waitlist requests.
- Prerequisite failure.
- FIFO promotion.
- Ineligible student skipping and retention.
- Invalid course ID.
- Dropping a non-enrolled student.
- Repeated drop.
- Concurrent enrollment.
- Concurrent duplicate requests.

Actual test execution results must be recorded separately.

### 12. Technology Stack

- C#
- .NET 8
- ASP.NET Core Web API
- xUnit
- SemaphoreSlim
- ConcurrentDictionary
- Swagger / OpenAPI

### 13. Limitations and Future Improvements

- Replace in-memory storage with a persistent database if required.
- Introduce database transactions and concurrency controls for multiple instances.
- Add authentication and authorization if required by a larger product.
- Extend prerequisite validation to use actual course-completion data.
- Add API endpoints for viewing enrollment and waitlist state if required.

### 14. Conclusion

The implementation demonstrates a focused course-registration workflow with capacity validation, prerequisite checks, FIFO waitlist promotion, concurrency protection within a single process, and automated tests.
