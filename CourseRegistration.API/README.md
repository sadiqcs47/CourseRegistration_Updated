
# Course Registration and FIFO Waitlist

## Overview

A .NET 8 course-registration application that supports student enrollment, course capacity validation, prerequisite checking, FIFO waitlist management, and automatic waitlist promotion when a student drops.

## Solution Structure

- CourseRegistration.Domain
- CourseRegistration.Application
- CourseRegistration.Infrastructure
- CourseRegistration.Api
- CourseRegistration.Tests
- Documentation

## Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- NuGet package restore

## Getting Started

1. Clone or download the solution.
2. Open CourseRegistration.sln in Visual Studio 2022.
3. Restore NuGet packages.
4. Build the solution.

## Running the API

Set CourseRegistration.Api as the startup project.

Run the application using F5 or:

```bash
dotnet run --project CourseRegistration.Api
```

Open the Swagger URL displayed by the application.

The application creates an Advanced C# offering with capacity 2 when it starts.

The generated CourseOfferingId is printed in the application console. Use this ID in API requests.

## API Endpoints

### Enroll a student

POST /api/course-registration/enroll

Example request:

```json
{
  "courseOfferingId": "YOUR-COURSE-OFFERING-GUID",
  "studentId": "STU001"
}
```

### Drop a student

POST /api/course-registration/drop

Example request:

```json
{
  "courseOfferingId": "YOUR-COURSE-OFFERING-GUID",
  "studentId": "STU001"
}
```

## Eligible Students

The initial in-memory prerequisite validator is configured with:

- STU001
- STU002
- STU003
- STU004
- STU005

Other student IDs fail prerequisite validation unless added to the validator.

## Running Automated Tests

From the solution root directory:

```bash
dotnet test
```

To run a specific test project:

```bash
dotnet test CourseRegistration.Tests
```

Record the actual test results when submitting the assessment.

## Business Assumptions

- Course capacity is fixed for the offering.
- Only eligible students can enroll or join the waitlist.
- Duplicate enrollment and waitlist entries are prevented.
- FIFO promotion is based on queue number.
- Ineligible waitlisted students are skipped but retained.
- A student cannot be enrolled and waitlisted simultaneously.

## Concurrency

The in-memory repository uses SemaphoreSlim to serialize state-changing operations for each course offering within the same application process.

## Limitations

- Data is not persisted.
- Restarting the application resets registration data.
- The locking strategy does not coordinate multiple application instances.
- Prerequisite validation uses an in-memory eligible-student list.

See Documentation/Design-Specification.md for additional design details.
