using DSWI_T2_04.Dtos;
using DSWI_T2_04.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_04.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _service.GetCoursesAsync();

            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await _service.GetCourseByIdAsync(id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCourse(
            RegisterCourseDto dto)
        {
            var course = await _service.SaveCourseAsync(dto);

            return CreatedAtAction(
                nameof(GetCourseById),
                new { id = course.Id },
                course
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(
            int id, RegisterCourseDto dto)
        {
            var result = await _service.UpdateCourseAsync(id, dto);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
