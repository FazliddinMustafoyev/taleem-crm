using Taleem.Application.DTOs.Student;

namespace Taleem.Application.Interfaces.Services;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync();
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task UpdateAsync(int id, UpdateStudentDto dto);
    Task DeleteAsync(int id);
}
