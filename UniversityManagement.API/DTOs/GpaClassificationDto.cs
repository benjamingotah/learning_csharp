using UniversityManagement.API.Models;

namespace UniversityManagement.API.DTOs;

public class GpaClassificationDto
{
    public string Category { get; set; } = string.Empty;
    public List<StudentGpaDto> Students { get; set; } = new();

}
