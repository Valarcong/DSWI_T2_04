using DSWI_T2_04.Data;
using DSWI_T2_04.Dtos;
using DSWI_T2_04.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_04.Repositories;

public sealed class StudentRegistrationRepository(AppDbContext context) : IStudentRegistrationRepository
{
    public async Task<IReadOnlyList<CourseOption>> ListCoursesAsync(CancellationToken cancellationToken = default)
    {
        return await context.Courses
            .AsNoTracking()
            .OrderBy(course => course.Name)
            .Select(course => new CourseOption(course.Id, course.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<int> RegisterAsync(StudentRegistration registration, CancellationToken cancellationToken = default)
    {
        var courseIds = registration.CourseIds.Distinct().ToArray();
        if (courseIds.Length == 0)
            throw new ArgumentException("Selecciona al menos un curso.", nameof(registration));

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var student = new Student
        {
            Name = registration.Name,
            DateOfBirth = registration.DateOfBirth,
            Email = registration.Email
        };

        context.Students.Add(student);
        await context.SaveChangesAsync(cancellationToken);

        context.StudentCourses.AddRange(courseIds.Select(courseId => new StudentCourse
        {
            StudentId = student.Id,
            CourseId = courseId
        }));

        // Si una insercion falla, disponer la transaccion sin confirmar revierte ambas operaciones.
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return student.Id;
    }
}
