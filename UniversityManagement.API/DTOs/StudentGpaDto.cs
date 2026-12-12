namespace UniversityManagement.API.DTOs;

public class StudentGpaDto
{
    public string Name { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public double GPA { get; set; }
}
