using Taleem.Domain.Entities.Common;

namespace Taleem.Application.DTOs.Payment;

public class UpdatePaymentDto
{
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public decimal? LeftAmount { get; set; }
    public decimal? Bonus { get; set; }
}
