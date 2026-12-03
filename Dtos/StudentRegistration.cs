namespace DSWI_T2_04.Dtos;

public sealed record StudentRegistration(string Name, DateOnly DateOfBirth, string Email, IReadOnlyCollection<int> CourseIds);
public sealed record CourseOption(int Id, string Name);
