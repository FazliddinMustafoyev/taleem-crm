namespace Taleem.Application.DTOs.Teacher;

public class TeacherDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string Email { get; set; } = default!;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = default!;
    public int GroupCount { get; set; }
    public decimal SalaryPercentage { get; set; }
}
