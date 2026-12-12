namespace UniversityManagement.API.DTOs;

public class StudentGpaStatisticsDto
{
    public int TotalStudents { get; set; }
    public double? HighestGPA { get; set; }
    public double? LowestGPA { get; set; }
    public double? AverageGPA { get; set; }
}