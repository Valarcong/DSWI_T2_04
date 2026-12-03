using DSWI_T2_04.Models;

namespace DSWI_T2_04.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetCoursesAsync();

        Task<Course?> GetCourseByIdAsync(int id);

        Task<Course> SaveCourseAsync(Course course);

        Task UpdateCourseAsync(Course course);
    }
}
