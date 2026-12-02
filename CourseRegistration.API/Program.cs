
using CourseRegistration.Application.Interfaces;
using CourseRegistration.Application.Services;
using CourseRegistration.Domain.Entities;
using CourseRegistration.Infrastructure.Repositories;
using CourseRegistration.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers.
builder.Services.AddControllers();

// Register Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Create one shared repository instance.
builder.Services.AddSingleton<InMemoryCourseOfferingRepository>();

// Use the same repository instance for the interface.
builder.Services.AddSingleton<ICourseOfferingRepository>(
    sp => sp.GetRequiredService<InMemoryCourseOfferingRepository>());

// Register prerequisite validator.
builder.Services.AddSingleton<IPrerequisiteValidator>(
    new InMemoryPrerequisiteValidator(
        new[]
        {
            "STU001",
            "STU002",
            "STU003",
            "STU004",
            "STU005"
        }));

// Register application service.
builder.Services.AddScoped<CourseRegistrationService>();

var app = builder.Build();

// Seed a course offering.
var repository = app.Services
    .GetRequiredService<InMemoryCourseOfferingRepository>();

var offering = new CourseOffering(
    "Advanced C#",
    capacity: 2);

repository.AddOffering(offering);

// Display offering ID for API requests.
Console.WriteLine("----------------------------------");
Console.WriteLine("Course Registration API Started");
Console.WriteLine($"Course: {offering.CourseName}");
Console.WriteLine($"Capacity: {offering.Capacity}");
Console.WriteLine($"Offering ID: {offering.Id}");
Console.WriteLine("----------------------------------");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
