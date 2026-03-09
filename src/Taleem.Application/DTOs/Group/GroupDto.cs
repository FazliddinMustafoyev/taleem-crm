namespace Taleem.Application.DTOs.Group;

public class GroupDto
{
    public int Id { get; set; }
    public string GroupName { get; set; } = default!;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = default!;
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = default!;
    public int StudentCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? RoomId { get; set; }
    public string? RoomName { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? DaysOfWeek { get; set; }
}
