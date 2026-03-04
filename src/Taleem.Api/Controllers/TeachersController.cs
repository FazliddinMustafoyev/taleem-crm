using Microsoft.AspNetCore.Mvc;
using Taleem.Application.DTOs.Teacher;
using Taleem.Application.Interfaces.Services;

namespace Taleem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _teacherService;

    public TeachersController(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TeacherDto>>> GetAll()
    {
        var teachers = await _teacherService.GetAllAsync();
        return Ok(teachers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TeacherDto>> GetById(int id)
    {
        var teacher = await _teacherService.GetByIdAsync(id);
        if (teacher == null) return NotFound();
        return Ok(teacher);
    }

    [HttpPost]
    public async Task<ActionResult<TeacherDto>> Create(CreateTeacherDto dto)
    {
        var teacher = await _teacherService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, teacher);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTeacherDto dto)
    {
        await _teacherService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _teacherService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/salary")]
    public async Task<ActionResult<TeacherSalaryDto>> GetSalary(int id, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var salary = await _teacherService.CalculateSalaryAsync(id, startDate, endDate);
        return Ok(salary);
    }

    [HttpGet("{id}/groups/count")]
    public async Task<ActionResult<int>> GetGroupCount(int id)
    {
        var count = await _teacherService.GetGroupCountAsync(id);
        return Ok(count);
    }

    [HttpGet("{id}/students/count")]
    public async Task<ActionResult<int>> GetStudentCount(int id)
    {
        var count = await _teacherService.GetStudentCountAsync(id);
        return Ok(count);
    }
}
