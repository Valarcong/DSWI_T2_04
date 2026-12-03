using DSWI_T2_04.Dtos;
using DSWI_T2_04.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_04.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRegistrationRepository _repository;

        public StudentController(IStudentRegistrationRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            StudentRegistration registration,
            CancellationToken cancellationToken)
        {
            try
            {
                var studentId = await _repository.RegisterAsync(
                    registration,
                    cancellationToken);

                return Ok(new
                {
                    Message = "Estudiante registrado correctamente",
                    StudentId = studentId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = "Error al registrar estudiante",
                    Error = ex.Message
                });
            }
        }
    }
}