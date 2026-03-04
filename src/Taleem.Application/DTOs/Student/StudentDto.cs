using Taleem.Domain.Entities.Common;

namespace Taleem.Application.DTOs.Student;

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }
    public int GroupId { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public bool IsPaid => PaymentStatus == PaymentStatus.Paid;
}
