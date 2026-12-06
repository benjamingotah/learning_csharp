namespace UniversityManagement.API.DTOs;

public class CreateStudentDto
{
    public string Name { get; init; } = string.Empty;
    public string StudentId { get; init; } = string.Empty;
    public int Age { get; init; }
    public double GPA { get; init; }

}