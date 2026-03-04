using Taleem.Domain.Entities.Common;

namespace Taleem.Application.DTOs.Payment;

public class CreatePaymentDto
{
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public decimal? Bonus { get; set; }
    public DateTime? ForMonth { get; set; }
}
