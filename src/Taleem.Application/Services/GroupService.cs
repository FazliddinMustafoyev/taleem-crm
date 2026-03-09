using Taleem.Application.DTOs.Group;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Interfaces.Services;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;

namespace Taleem.Application.Services;

public class GroupService : IGroupService
{
    private readonly IGroupRepository _groupRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;

    public GroupService(
        IGroupRepository groupRepository,
        ICourseRepository courseRepository,
        ITeacherRepository teacherRepository)
    {
        _groupRepository = groupRepository;
        _courseRepository = courseRepository;
        _teacherRepository = teacherRepository;
    }

    public async Task<List<GroupDto>> GetAllAsync()
    {
        var groups = await _groupRepository.GetAllAsync();

        return groups.Select(g => new GroupDto
        {
            Id = g.Id,
            GroupName = g.GroupName,
            CourseId = g.CourseId,
            CourseName = g.Course?.CourseName ?? "",
            TeacherId = g.TeacherId,
            TeacherName = g.Teacher != null ? $"{g.Teacher.FirstName} {g.Teacher.LastName}" : "",
            StudentCount = g.StudentCount,
            StartDate = g.StartDate,
            EndDate = g.EndDate,
            RoomId = g.RoomId,
            RoomName = g.Room?.Name,
            StartTime = g.StartTime,
            EndTime = g.EndTime,
            DaysOfWeek = g.DaysOfWeek
        }).ToList();
    }

    public async Task<GroupDto?> GetByIdAsync(int id)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group == null) return null;

        return new GroupDto
        {
            Id = group.Id,
            GroupName = group.GroupName,
            CourseId = group.CourseId,
            CourseName = group.Course?.CourseName ?? "",
            TeacherId = group.TeacherId,
            TeacherName = group.Teacher != null ? $"{group.Teacher.FirstName} {group.Teacher.LastName}" : "",
            StudentCount = group.StudentCount,
            StartDate = group.StartDate,
            EndDate = group.EndDate,
            RoomId = group.RoomId,
            RoomName = group.Room?.Name,
            StartTime = group.StartTime,
            EndTime = group.EndTime,
            DaysOfWeek = group.DaysOfWeek
        };
    }

    public async Task<GroupDto> CreateAsync(CreateGroupDto dto)
    {
        var course = await _courseRepository.GetByIdAsync(dto.CourseId);
        if (course == null) throw new Exception("Course not found");

        var teacher = await _teacherRepository.GetByIdAsync(dto.TeacherId);
        if (teacher == null) throw new Exception("Teacher not found");

        var group = new Group
        {
            GroupName = dto.GroupName,
            CourseId = dto.CourseId,
            Course = course,
            TeacherId = dto.TeacherId,
            Teacher = teacher,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            RoomId = dto.RoomId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            DaysOfWeek = dto.DaysOfWeek,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _groupRepository.AddAsync(group);
        await _groupRepository.SaveChangesAsync();

        return new GroupDto
        {
            Id = group.Id,
            GroupName = group.GroupName,
            CourseId = group.CourseId,
            CourseName = course.CourseName,
            TeacherId = group.TeacherId,
            TeacherName = $"{teacher.FirstName} {teacher.LastName}",
            StudentCount = 0,
            StartDate = group.StartDate,
            EndDate = group.EndDate,
            RoomId = group.RoomId,
            StartTime = group.StartTime,
            EndTime = group.EndTime,
            DaysOfWeek = group.DaysOfWeek
        };
    }

    public async Task UpdateAsync(int id, UpdateGroupDto dto)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group == null) throw new Exception("Group not found");

        // Reload Course if it changed
        if (group.CourseId != dto.CourseId)
        {
            var course = await _courseRepository.GetByIdAsync(dto.CourseId);
            if (course == null) throw new Exception("Course not found");
            group.Course = course;
        }

        // Reload Teacher if it changed
        if (group.TeacherId != dto.TeacherId)
        {
            var teacher = await _teacherRepository.GetByIdAsync(dto.TeacherId);
            if (teacher == null) throw new Exception("Teacher not found");
            group.Teacher = teacher;
        }

        group.GroupName = dto.GroupName;
        group.CourseId = dto.CourseId;
        group.TeacherId = dto.TeacherId;
        group.StartDate = dto.StartDate;
        group.EndDate = dto.EndDate;
        group.RoomId = dto.RoomId;
        group.StartTime = dto.StartTime;
        group.EndTime = dto.EndTime;
        group.DaysOfWeek = dto.DaysOfWeek;
        group.UpdatedAt = DateTime.UtcNow;

        _groupRepository.Update(group);
        await _groupRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group == null) throw new Exception("Group not found");

        _groupRepository.Delete(group);
        await _groupRepository.SaveChangesAsync();
    }
}
