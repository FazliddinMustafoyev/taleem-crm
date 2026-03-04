namespace Taleem.Application.DTOs.Teacher;

public class TeacherSalaryDto
{
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = default!;
    public int TotalLessons { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal Amount { get; set; }
}
