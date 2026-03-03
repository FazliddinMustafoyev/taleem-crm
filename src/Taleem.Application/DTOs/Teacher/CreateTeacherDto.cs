namespace Taleem.Application.DTOs.Teacher;

public class CreateTeacherDto
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public int CourseId { get; set; }
    public decimal SalaryPerLesson { get; set; }
}

public class UpdateTeacherDto
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string CourseName { get; set; } = default!;
    public int GroupCount { get; set; }
    public decimal SalaryPerLesson { get; set; }
}

public class TeacherDto
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string CourseName { get; set; } = default!;
    public int GroupCount { get; set; }
    public decimal SalaryPerLesson { get; set; }
}
