namespace Taleem.Application.DTOs.Group;

public class CreateGroupDto
{
    public string GroupName { get; set; } = default!;
    public int CourseId { get; set; }
    public int TeacherId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? RoomId { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? DaysOfWeek { get; set; }
}
