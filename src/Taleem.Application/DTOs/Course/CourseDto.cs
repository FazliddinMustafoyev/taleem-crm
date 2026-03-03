namespace Taleem.Application.DTOs.Course;

public class CourseDto
{
    public int Id { get; set; }
    public string CourseName { get; set; } = default!;
    public int TeacherCount { get; set; }
    public int GroupCount { get; set; }
}
