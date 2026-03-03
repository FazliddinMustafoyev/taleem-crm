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
}
