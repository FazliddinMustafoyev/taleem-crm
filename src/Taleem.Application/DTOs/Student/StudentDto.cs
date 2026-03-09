using Taleem.Domain.Entities.Common;

namespace Taleem.Application.DTOs.Student;

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? ParentName { get; set; }
    public string? ParentPhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int GroupId { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public bool IsPaid => PaymentStatus == PaymentStatus.Paid;
}
