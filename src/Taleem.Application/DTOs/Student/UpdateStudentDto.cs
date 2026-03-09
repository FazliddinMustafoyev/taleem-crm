namespace Taleem.Application.DTOs.Student;

public class UpdateStudentDto
{
    public required string FirstName { get; set; } = default!;
    public required string LastName { get; set; } = default!;
    public required string PhoneNumber { get; set; } = default!;
    public string? ParentName { get; set; }
    public string? ParentPhoneNumber { get; set; }
    public  DateTime DateOfBirth { get; set; }
    public int GroupId { get; set; }
}
