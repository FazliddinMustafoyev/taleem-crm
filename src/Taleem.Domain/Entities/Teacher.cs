using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Teacher : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string PasswordSalt { get; set; }
    public int CourseId { get; set; }
    public required Course Course {  get; set; }
    public decimal SalaryPercentage { get; set; }
    public List<Group> Groups { get; set; } = new();
    public int GroupCount => Groups.Count;

}
