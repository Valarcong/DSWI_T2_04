
using DSWI_T2_04.Dtos;

namespace DSWI_T2_04.Services;

public interface IStudentService
{
    // Obtener los cursos disponibles
    Task<IReadOnlyList<CourseOption>> GetAvailableCoursesAsync(
        CancellationToken cancellationToken = default
    );

    // Registrar estudiante y cursos seleccionados
    Task<int> RegisterStudentAsync(
        StudentRegistration registration,
        CancellationToken cancellationToken = default
    );
}
