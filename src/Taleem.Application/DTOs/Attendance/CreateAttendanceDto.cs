namespace Taleem.Application.DTOs.Attendance;

public class CreateAttendanceDto
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public DateTime LessonDate { get; set; }
    public bool IsPresent { get; set; }
    public bool IsLate { get; set; }
}
