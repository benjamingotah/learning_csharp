using Microsoft.AspNetCore.Mvc;
using UniversityManagement.API.Models;
using UniversityManagement.API.DTOs;
using UniversityManagement.API.Services;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace UniversityManagement.API.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly UniversityService _universityService;

    public StudentsController(UniversityService service)
    {
        _universityService = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAllStudents()
    {
        var students = await _universityService.GetAllStudentsAsync();
        return Ok(students);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
    {
        await _universityService.AddStudentAsync(dto);

        return CreatedAtAction(
            nameof(GetAllStudents),
            null,
            "Student created successfully!"
        );
    }

    [HttpGet("{studentId}")]
    public async Task<IActionResult> GetStudentById(string studentId)
    {
      var student = await _universityService.FindStudentAsync(studentId);
        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpPut("{studentId}/gpa")]
    public async Task<IActionResult> UpdateStudentGPA(string studentId, UpdateStudentGpaDto dto)
    {
        if (string.IsNullOrWhiteSpace(studentId))
        {
            return BadRequest("Student ID is required.");
        }


        try
        {
            await _universityService.UpdateStudentGPAAsync(studentId, dto.GPA);
            return Ok(new
            {
                Message = "Student GPA updated successfully!",
                NewGPA = dto.GPA
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Student not found");
        }
        catch(ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
        
    }
    [HttpDelete("{studentId}")]

    public async Task<IActionResult> DeleteStudent(string studentId)
    {
        try
        {
            await _universityService.DeleteStudentAsync(studentId);
            return Ok($"student ID {studentId} deleted successfully!");
        }
        catch(KeyNotFoundException)
        {
            return NotFound($"Student with ID {studentId} was not found.");
        }
    }

    [HttpGet("members")]
    public async Task<ActionResult<List<UniversityMember>>> GetAllMembers()
    {
       var members = await _universityService.GetAllMembersAsync();
        return Ok(members);
    }

    [HttpGet("gpa-classifications")]
    public async Task<ActionResult<List<GpaClassificationDto>>> GetStudentGpaClassification()
    {
       var result = await _universityService.GetStudentsByGPAClassificationAsync();
        return Ok(result);
    }

    [HttpGet("gpa-statistics")]
    public async Task<ActionResult<List<StudentGpaStatisticsDto>>> GetStudentStatistics()
    {
        var result = await _universityService.GetStudentGpaStatisticsAsync();
        return Ok(result);

    }

    
}