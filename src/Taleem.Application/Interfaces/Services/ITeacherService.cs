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
    Task<decimal> CalculateMonthlySalaryAsync(int teacherId, int year, int month);

    // Statistics
    Task<int> GetGroupCountAsync(int teacherId);
    Task<int> GetStudentCountAsync(int teacherId);
}