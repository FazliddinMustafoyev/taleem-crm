using Taleem.Application.DTOs.Attendance;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Interfaces.Services;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;

namespace Taleem.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly INotificationService _notificationService;

    public AttendanceService(
        IAttendanceRepository attendanceRepository,
        IStudentRepository studentRepository,
        IGroupRepository groupRepository,
        INotificationService notificationService)
    {
        _attendanceRepository = attendanceRepository;
        _studentRepository = studentRepository;
        _groupRepository = groupRepository;
        _notificationService = notificationService;
    }

    public async Task<List<AttendanceDto>> GetAllAsync()
    {
        var attendances = await _attendanceRepository.GetAllAsync();

        return attendances.Select(a => new AttendanceDto
        {
            Id = a.Id,
            StudentId = a.Student.Id,
            StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
            GroupId = a.Group.Id,
            GroupName = a.Group.GroupName,
            LessonDate = a.LessonDate,
            IsPresent = a.IsPresent,
            IsLate = a.IsLate
        }).ToList();
    }

    public async Task<List<AttendanceDto>> GetByGroupIdAsync(int groupId)
    {
        var attendances = await _attendanceRepository.GetByGroupIdAsync(groupId);

        return attendances.Select(a => new AttendanceDto
        {
            Id = a.Id,
            StudentId = a.Student.Id,
            StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
            GroupId = a.Group.Id,
            GroupName = a.Group.GroupName,
            LessonDate = a.LessonDate,
            IsPresent = a.IsPresent,
            IsLate = a.IsLate
        }).ToList();
    }

    public async Task<List<AttendanceDto>> GetByStudentIdAsync(int studentId)
    {
        var attendances = await _attendanceRepository.GetByStudentIdAsync(studentId);

        return attendances.Select(a => new AttendanceDto
        {
            Id = a.Id,
            StudentId = a.Student.Id,
            StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
            GroupId = a.Group.Id,
            GroupName = a.Group.GroupName,
            LessonDate = a.LessonDate,
            IsPresent = a.IsPresent,
            IsLate = a.IsLate
        }).ToList();
    }

    public async Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student == null) throw new Exception("Student not found");

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group == null) throw new Exception("Group not found");

        var attendance = new Attendance
        {
            Student = student,
            Group = group,
            LessonDate = dto.LessonDate,
            IsPresent = dto.IsPresent,
            IsLate = dto.IsLate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _attendanceRepository.AddAsync(attendance);
        await _attendanceRepository.SaveChangesAsync();

        // Send Notification if Absent
        if (!attendance.IsPresent && !string.IsNullOrEmpty(student.ParentPhoneNumber))
        {
            await _notificationService.SendAttendanceAlertAsync(
                student.ParentPhoneNumber, 
                $"{student.FirstName} {student.LastName}", 
                true);
        }

        return new AttendanceDto
        {
            Id = attendance.Id,
            StudentId = student.Id,
            StudentName = $"{student.FirstName} {student.LastName}",
            GroupId = group.Id,
            GroupName = group.GroupName,
            LessonDate = attendance.LessonDate,
            IsPresent = attendance.IsPresent,
            IsLate = attendance.IsLate
        };
    }

    public async Task BulkCreateAsync(BulkAttendanceDto dto)
    {
        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group == null) throw new Exception("Group not found");

        foreach (var studentAttendance in dto.Students)
        {
            var student = await _studentRepository.GetByIdAsync(studentAttendance.StudentId);
            if (student == null) continue;

            var attendance = new Attendance
            {
                Student = student,
                Group = group,
                LessonDate = dto.LessonDate,
                IsPresent = studentAttendance.IsPresent,
                IsLate = studentAttendance.IsLate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _attendanceRepository.AddAsync(attendance);

            // Notify parent if student is absent
            if (!attendance.IsPresent && !string.IsNullOrEmpty(student.ParentPhoneNumber))
            {
                await _notificationService.SendAttendanceAlertAsync(
                    student.ParentPhoneNumber,
                    $"{student.FirstName} {student.LastName}",
                    true);
            }
        }

        await _attendanceRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(id);
        if (attendance == null) throw new Exception("Attendance record not found");

        _attendanceRepository.Delete(attendance);
        await _attendanceRepository.SaveChangesAsync();
    }
}
