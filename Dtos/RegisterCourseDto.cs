using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_04.Dtos
{
    public class RegisterCourseDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Credit { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }
    }
}
