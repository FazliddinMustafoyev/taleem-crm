using Taleem.Application.DTOs.Student;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Interfaces.Services;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;
using Taleem.Domain.Entities.Common;

namespace Taleem.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IGroupRepository _groupRepository;

    public StudentService(
        IStudentRepository studentRepository,
        IGroupRepository groupRepository)
    {
        _studentRepository = studentRepository;
        _groupRepository = groupRepository;
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await _studentRepository.GetAllAsync();

        return students.Select(s => new StudentDto
        {
            Id = s.Id,
            FullName = $"{s.FirstName} {s.LastName}",
            DateOfBirth = s.DateOfBirth,
            GroupId = s.GroupId
        }).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);

        if (student == null)
            return null;

        return new StudentDto
        {
            Id = student.Id,
            FullName = $"{student.FirstName} {student.LastName}",
            DateOfBirth = student.DateOfBirth,
            GroupId = student.GroupId
        };
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var group = await _groupRepository.GetByIdAsync(dto.GroupId);

        if (group == null)
            throw new Exception("Group not found");

        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.BirthDate,
            PhoneNumber = dto.PhoneNumber,
            GroupId = dto.GroupId,
            Status = StudentStatusEnum.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            StartedTime = DateTime.UtcNow
        };

        await _studentRepository.AddAsync(student);
        await _studentRepository.SaveChangesAsync();

        return new StudentDto
        {
            Id = student.Id,
            FullName = $"{student.FirstName} {student.LastName}",
            DateOfBirth = student.DateOfBirth,
            GroupId = student.GroupId
        };
    }

    public async Task UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(id);

        if (student == null)
            throw new Exception("Student not found");

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);

        if (group == null)
            throw new Exception("Group not found");

        student.FirstName = dto.FirstName;
        student.LastName = dto.LastName;
        student.PhoneNumber = dto.PhoneNumber;
        student.DateOfBirth = dto.DateOfBirth;
        student.GroupId = dto.GroupId;
        student.UpdatedAt = DateTime.UtcNow;

        _studentRepository.Update(student);
        await _studentRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);

        if (student == null)
            throw new Exception("Student not found");

        _studentRepository.Delete(student);
        await _studentRepository.SaveChangesAsync();
    }
}