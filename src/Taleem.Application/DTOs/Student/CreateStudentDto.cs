namespace Taleem.Application.DTOs.Student;

public class CreateStudentDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public int GroupId { get; set; }
}
