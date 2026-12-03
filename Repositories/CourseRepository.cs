using DSWI_T2_04.Data;
using DSWI_T2_04.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_04.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _dbContext;

        public CourseRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Course>> GetCoursesAsync()
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _dbContext.Courses.FindAsync(id);
        }

        public async Task<Course> SaveCourseAsync(Course course)
        {
            _dbContext.Courses.Add(course);

            await _dbContext.SaveChangesAsync();

            return course;
        }

        public async Task UpdateCourseAsync(Course course)
        {
            _dbContext.Courses.Update(course);

            await _dbContext.SaveChangesAsync();
        }
    }
}
