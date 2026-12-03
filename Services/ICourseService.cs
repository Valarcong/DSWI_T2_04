using DSWI_T2_04.Dtos;

namespace DSWI_T2_04.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetCoursesAsync();

        Task<CourseDto?> GetCourseByIdAsync(int id);

        Task<CourseDto> SaveCourseAsync(RegisterCourseDto dto);

        Task<bool> UpdateCourseAsync(int id, RegisterCourseDto dto);
    }
}
