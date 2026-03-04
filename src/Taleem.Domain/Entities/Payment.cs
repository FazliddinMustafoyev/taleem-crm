using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Payment : BaseEntity
{
    public required DateTime PaymentDate { get; set; }
    public required DateTime WarningDate { get; set; }
    public  decimal Amount { get; set; }
    public required PaymentStatus Status { get; set; }
    public decimal? LeftAmount { get; set; }
    public decimal? Bonus { get; set; }
    public DateTime? ForMonth { get; set; }

    // Navigation
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}
