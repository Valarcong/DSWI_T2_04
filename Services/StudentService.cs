
using DSWI_T2_04.Dtos;
using DSWI_T2_04.Repositories;

namespace DSWI_T2_04.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRegistrationRepository _repository;

    // Constructor: recibe el repositorio
    public StudentService(
        IStudentRegistrationRepository repository)
    {
        _repository = repository;
    }

    // Obtener los cursos disponibles
    public Task<IReadOnlyList<CourseOption>> GetAvailableCoursesAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.ListCoursesAsync(cancellationToken);
    }

    // Registrar estudiante y cursos seleccionados
    public Task<int> RegisterStudentAsync(
        StudentRegistration registration,
        CancellationToken cancellationToken = default)
    {
        return _repository.RegisterAsync(
            registration,
            cancellationToken
        );
    }
}
