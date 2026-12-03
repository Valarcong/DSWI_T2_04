namespace DSWI_T2_04.Dtos
{
    public record CourseDto(
        int Id,
        string Name,
        int Credit,
        string? Description
    );
}
