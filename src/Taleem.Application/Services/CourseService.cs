using Taleem.Application.DTOs.Course;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Interfaces.Services;
using Taleem.Domain.Entities;

namespace Taleem.Application.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<List<CourseDto>> GetAllAsync()
    {
        var courses = await _courseRepository.GetAllAsync();

        return courses.Select(c => new CourseDto
        {
            Id = c.Id,
            CourseName = c.CourseName,
            TeacherCount = c.Teachers.Count,
            GroupCount = c.Groups.Count
        }).ToList();
    }

    public async Task<CourseDto?> GetByIdAsync(int id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) return null;

        return new CourseDto
        {
            Id = course.Id,
            CourseName = course.CourseName,
            TeacherCount = course.Teachers.Count,
            GroupCount = course.Groups.Count
        };
    }

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        var course = new Course
        {
            CourseName = dto.CourseName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _courseRepository.AddAsync(course);
        await _courseRepository.SaveChangesAsync();

        return new CourseDto
        {
            Id = course.Id,
            CourseName = course.CourseName,
            TeacherCount = 0,
            GroupCount = 0
        };
    }

    public async Task UpdateAsync(int id, UpdateCourseDto dto)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) throw new Exception("Course not found");

        course.CourseName = dto.CourseName;
        course.UpdatedAt = DateTime.UtcNow;

        _courseRepository.Update(course);
        await _courseRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) throw new Exception("Course not found");

        _courseRepository.Delete(course);
        await _courseRepository.SaveChangesAsync();
    }
}
