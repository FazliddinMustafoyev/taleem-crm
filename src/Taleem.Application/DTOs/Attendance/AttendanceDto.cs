namespace Taleem.Application.DTOs.Attendance;

public class AttendanceDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = default!;
    public DateTime LessonDate { get; set; }
    public bool IsPresent { get; set; }
    public bool IsLate { get; set; }
}
