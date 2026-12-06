using Microsoft.AspNetCore.Mvc;
using UniversityManagement.API.Models;
using UniversityManagement.API.DTOs;
using UniversityManagement.API.Services;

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
    public ActionResult<List<Student>> GetAllStudents()
    {
        var students = _universityService.GetAllStudents();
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

}