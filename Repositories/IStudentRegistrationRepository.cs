using DSWI_T2_04.Dtos;

namespace DSWI_T2_04.Repositories;

public interface IStudentRegistrationRepository
{
    Task<IReadOnlyList<CourseOption>> ListCoursesAsync(CancellationToken cancellationToken = default);
    Task<int> RegisterAsync(StudentRegistration registration, CancellationToken cancellationToken = default);
}
