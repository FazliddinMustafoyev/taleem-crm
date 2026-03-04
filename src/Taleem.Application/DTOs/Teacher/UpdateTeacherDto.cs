namespace Taleem.Application.DTOs.Teacher;

public class UpdateTeacherDto
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string Email { get; set; } = default!;
    public int CourseId { get; set; }
    public decimal SalaryPercentage { get; set; }
}
