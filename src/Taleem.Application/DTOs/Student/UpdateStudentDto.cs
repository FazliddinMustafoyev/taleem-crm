namespace Taleem.Application.DTOs.Student;

public class UpdateStudentDto
{
    public  string FirstName { get; set; }
    public  string LastName { get; set; }

    public  string PhoneNumber { get; set; }
    public  DateTime DateOfBirth { get; set; }
    public int GroupId { get; set; }
}
