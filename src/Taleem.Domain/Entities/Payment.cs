using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Payment : BaseEntity
{
    public required DateTime PaymentDate { get; set; }
    public required DateTime WarningDate { get; set; }
    public required double Amount { get; set; }
    public required PaymentStatus Status { get; set; }
    public double? LeftAmount { get; set; }
    public double? Bonus { get; set; }
}
