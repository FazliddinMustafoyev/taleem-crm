using System.Security.Cryptography;
using System.Text;
using Taleem.Application.DTOs.Teacher;
using Taleem.Application.Interfaces.Services;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;

namespace Taleem.Application.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IAttendanceRepository _attendanceRepository;

    public TeacherService(ITeacherRepository teacherRepository, IAttendanceRepository attendanceRepository)
    {
        _teacherRepository = teacherRepository;
        _attendanceRepository = attendanceRepository;
    }

    public async Task<List<TeacherDto>> GetAllAsync()
    {
        var teachers = await _teacherRepository.GetAllAsync();

        return teachers.Select(t => new TeacherDto
        {
            Id = t.Id,
            FullName = $"{t.FirstName} {t.LastName}",
            PhoneNumber = t.PhoneNumber,
            Email = t.Email,
            CourseId = t.CourseId,
            CourseName = t.Course?.CourseName ?? "",
            GroupCount = t.GroupCount,
            SalaryPerLesson = t.SalaryPerLesson
        }).ToList();
    }

    public async Task<TeacherDto?> GetByIdAsync(int id)
    {
        var teacher = await _teacherRepository.GetByIdAsync(id);
        if (teacher == null) return null;

        return new TeacherDto
        {
            Id = teacher.Id,
            FullName = $"{teacher.FirstName} {teacher.LastName}",
            PhoneNumber = teacher.PhoneNumber,
            Email = teacher.Email,
            CourseId = teacher.CourseId,
            CourseName = teacher.Course?.CourseName ?? "",
            GroupCount = teacher.GroupCount,
            SalaryPerLesson = teacher.SalaryPerLesson
        };
    }

    public async Task<TeacherDto> CreateAsync(CreateTeacherDto dto)
    {
        using var hmac = new HMACSHA512();

        var teacher = new Teacher
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password))),
            PasswordSalt = Convert.ToBase64String(hmac.Key),
            CourseId = dto.CourseId,
            SalaryPerLesson = dto.SalaryPerLesson,
            Course = null!,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _teacherRepository.AddAsync(teacher);
        await _teacherRepository.SaveChangesAsync();

        return new TeacherDto
        {
            Id = teacher.Id,
            FullName = $"{teacher.FirstName} {teacher.LastName}",
            PhoneNumber = teacher.PhoneNumber,
            Email = teacher.Email,
            CourseId = teacher.CourseId,
            GroupCount = 0,
            SalaryPerLesson = teacher.SalaryPerLesson
        };
    }

    public async Task UpdateAsync(int id, UpdateTeacherDto dto)
    {
        var teacher = await _teacherRepository.GetByIdAsync(id);
        if (teacher == null) throw new Exception("Teacher not found");

        teacher.FirstName = dto.FirstName;
        teacher.LastName = dto.LastName;
        teacher.PhoneNumber = dto.PhoneNumber;
        teacher.Email = dto.Email;
        teacher.CourseId = dto.CourseId;
        teacher.SalaryPerLesson = dto.SalaryPerLesson;
        teacher.UpdatedAt = DateTime.UtcNow;

        _teacherRepository.Update(teacher);
        await _teacherRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var teacher = await _teacherRepository.GetByIdAsync(id);
        if (teacher == null) throw new Exception("Teacher not found");

        _teacherRepository.Delete(teacher);
        await _teacherRepository.SaveChangesAsync();
    }

    public async Task<TeacherSalaryDto> CalculateSalaryAsync(int teacherId, DateTime startDate, DateTime endDate)
    {
        var teacher = await _teacherRepository.GetByIdAsync(teacherId);
        if (teacher == null) throw new Exception("Teacher not found");

        // Get all attendance records for this teacher's groups within the date range
        var groupIds = teacher.Groups.Select(g => g.Id).ToList();
        var allAttendances = await _attendanceRepository.GetAllAsync();
        
        var lessonDates = allAttendances
            .Where(a => groupIds.Contains(a.Group.Id) && a.LessonDate >= startDate && a.LessonDate <= endDate)
            .Select(a => new { a.Group.Id, Date = a.LessonDate.Date })
            .Distinct()
            .ToList();

        int totalLessons = lessonDates.Count;

        return new TeacherSalaryDto
        {
            TeacherId = teacher.Id,
            TeacherName = $"{teacher.FirstName} {teacher.LastName}",
            TotalLessons = totalLessons,
            Amount = totalLessons * teacher.SalaryPerLesson
        };
    }

    public async Task<int> GetGroupCountAsync(int teacherId)
    {
        var teacher = await _teacherRepository.GetByIdAsync(teacherId);
        if (teacher == null) throw new Exception("Teacher not found");
        return teacher.GroupCount;
    }

    public async Task<int> GetStudentCountAsync(int teacherId)
    {
        var teacher = await _teacherRepository.GetByIdAsync(teacherId);
        if (teacher == null) throw new Exception("Teacher not found");
        return teacher.Groups.Sum(g => g.StudentCount);
    }
}
