using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Student : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public required string PhoneNumber { get; set; }
    public string? ParentName { get; set; }
    public string? ParentPhoneNumber { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required StudentStatusEnum Status { get; set; }

    //Navigation
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public List<Payment> Payments { get; set; } = new();

    public DateTime? FinishedTime { get; set; }
    public DateTime? StartedTime { get; set; }

}
