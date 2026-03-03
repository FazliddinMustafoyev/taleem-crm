namespace Taleem.Application.DTOs.Attendance;

public class BulkAttendanceDto
{
    public int GroupId { get; set; }
    public DateTime LessonDate { get; set; }
    public List<StudentAttendanceDto> Students { get; set; } = new();
}

public class StudentAttendanceDto
{
    public int StudentId { get; set; }
    public bool IsPresent { get; set; }
    public bool IsLate { get; set; }
}
