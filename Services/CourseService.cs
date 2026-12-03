using DSWI_T2_04.Dtos;
using DSWI_T2_04.Models;
using DSWI_T2_04.Repositories;

namespace DSWI_T2_04.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CourseDto>> GetCoursesAsync()
        {
            var courses = await _repository.GetCoursesAsync();

            return courses.Select(course => new CourseDto(
                course.Id,
                course.Name,
                course.Credit,
                course.Description
            )).ToList();
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            var course = await _repository.GetCourseByIdAsync(id);

            if (course == null)
                return null;

            return new CourseDto(
                course.Id,
                course.Name,
                course.Credit,
                course.Description
            );
        }

        public async Task<CourseDto> SaveCourseAsync(RegisterCourseDto dto)
        {
            var course = new Course
            {
                Name = dto.Name,
                Credit = dto.Credit,
                Description = dto.Description
            };

            var result = await _repository.SaveCourseAsync(course);

            return new CourseDto(
                result.Id,
                result.Name,
                result.Credit,
                result.Description
            );
        }

        public async Task<bool> UpdateCourseAsync(
            int id, RegisterCourseDto dto)
        {
            var course = await _repository.GetCourseByIdAsync(id);

            if (course == null)
                return false;

            course.Name = dto.Name;
            course.Credit = dto.Credit;
            course.Description = dto.Description;

            await _repository.UpdateCourseAsync(course);

            return true;
        }
    }
}
