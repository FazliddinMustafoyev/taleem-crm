using Microsoft.AspNetCore.Mvc;
using Taleem.Application.DTOs.Attendance;
using Taleem.Application.Interfaces.Services;

namespace Taleem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendancesController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendancesController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AttendanceDto>>> GetAll()
    {
        var attendances = await _attendanceService.GetAllAsync();
        return Ok(attendances);
    }

    [HttpGet("group/{groupId}")]
    public async Task<ActionResult<List<AttendanceDto>>> GetByGroupId(int groupId)
    {
        var attendances = await _attendanceService.GetByGroupIdAsync(groupId);
        return Ok(attendances);
    }

    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<AttendanceDto>>> GetByStudentId(int studentId)
    {
        var attendances = await _attendanceService.GetByStudentIdAsync(studentId);
        return Ok(attendances);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto dto)
    {
        var attendance = await _attendanceService.CreateAsync(dto);
        return Ok(attendance);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkCreate(BulkAttendanceDto dto)
    {
        await _attendanceService.BulkCreateAsync(dto);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _attendanceService.DeleteAsync(id);
        return NoContent();
    }
}
