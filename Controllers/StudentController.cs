
using DSWI_T2_04.Dtos;
using DSWI_T2_04.Services;
using DSWI_T2_04.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace DSWI_T2_04.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new StudentRegistrationViewModel
            {
                AvailableCourses =
                    await _studentService.GetAvailableCoursesAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            StudentRegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var registration = new StudentRegistration(
                        model.Name,
                        model.DateOfBirth!.Value,
                        model.Email,
                        model.CourseIds
                    );

                    await _studentService.RegisterStudentAsync(
                        registration
                    );

                    TempData["Success"] =
                        "Estudiante registrado correctamente.";

                    return RedirectToAction(nameof(Create));
                }
                catch (DbUpdateException ex)
                    when (ex.InnerException is SqlException sql
                    && (sql.Number == 2601 || sql.Number == 2627))
                {
                    ModelState.AddModelError(
                        nameof(model.Email),
                        "El correo electrónico ya está registrado."
                    );
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "No se pudo completar el registro. "
                        + "No se guardaron los cambios."
                    );
                }
            }

            model.AvailableCourses =
                await _studentService.GetAvailableCoursesAsync();

            return View(model);
        }
    }
}
