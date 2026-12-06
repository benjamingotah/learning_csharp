namespace UniversityManagement.API.DTOs;

public class StudentSummaryDto
{
    public required string Name { get; set; } 
    public required string StudentId { get; set; }
    public double GPA { get; set; }
}