using Taleem.Domain.Entities.Common;

namespace Taleem.Application.DTOs.Payment;

public class PaymentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public DateTime PaymentDate { get; set; }
    public DateTime WarningDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public decimal? LeftAmount { get; set; }
    public decimal? Bonus { get; set; }
    public DateTime? ForMonth { get; set; }
    public string? GroupName { get; set; }
}
