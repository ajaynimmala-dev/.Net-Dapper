using BasicCRUD.Models;
using BasicCRUD.Services;
using Microsoft.AspNetCore.Mvc;

namespace BasicCRUD.Controllers;

[Route("api/Student")]
[ApiController]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _service.GetAll();
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetById(id);

        if (student == null)
            return NotFound("Student not found");

        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student student)
    {
        var result = await _service.Add(student);

        return Ok(new
        {
            Message = "Student added successfully",
            RowsAffected = result
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Student student)
    {
        var result = await _service.Update(id, student);

        if (result == 0)
            return NotFound("Student not found");

        return Ok("Student updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.Delete(id);

        if (result == 0)
            return NotFound("Student not found");

        return Ok("Student deleted successfully");
    }
}