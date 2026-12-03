
using System.ComponentModel.DataAnnotations;
using DSWI_T2_04.Dtos;

namespace DSWI_T2_04.ViewModel
{
    public class StudentRegistrationViewModel
    {
        [Required(ErrorMessage = "Ingrese el nombre del estudiante.")]
        [StringLength(100)]
        [Display(Name = "Nombre completo")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la fecha de nacimiento.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Ingrese el correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(100)]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [MinLength(1, ErrorMessage = "Seleccione al menos un curso.")]
        [Display(Name = "Cursos seleccionados")]
        public List<int> CourseIds { get; set; } = new();

        public IReadOnlyList<CourseOption> AvailableCourses { get; set; }
            = Array.Empty<CourseOption>();
    }
}
