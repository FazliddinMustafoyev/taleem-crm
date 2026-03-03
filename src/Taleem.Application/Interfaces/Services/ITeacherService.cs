using Taleem.Application.DTOs.Teacher;

namespace Taleem.Application.Interfaces.Services;

public interface ITeacherService
{
    // CRUD
    Task<List<TeacherDto>> GetAllAsync();
    Task<TeacherDto?> GetByIdAsync(int id);
    Task<TeacherDto> CreateAsync(CreateTeacherDto dto);
    Task UpdateAsync(int id, UpdateTeacherDto dto);
    Task DeleteAsync(int id);

    // Salary
    Task<TeacherSalaryDto> CalculateSalaryAsync(int teacherId, DateTime startDate, DateTime endDate);

    // Statistics
    Task<int> GetGroupCountAsync(int teacherId);
    Task<int> GetStudentCountAsync(int teacherId);
}