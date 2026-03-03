using Taleem.Application.DTOs.Attendance;

namespace Taleem.Application.Interfaces.Services;

public interface IAttendanceService
{
    Task<List<AttendanceDto>> GetAllAsync();
    Task<List<AttendanceDto>> GetByGroupIdAsync(int groupId);
    Task<List<AttendanceDto>> GetByStudentIdAsync(int studentId);
    Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto);
    Task BulkCreateAsync(BulkAttendanceDto dto);
    Task DeleteAsync(int id);
}
