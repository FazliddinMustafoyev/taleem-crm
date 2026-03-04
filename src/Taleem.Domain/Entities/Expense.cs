using System;
using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Expense : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public required DateTime ExpenseDate { get; set; }
    public required string Category { get; set; } // Electricity, Rent, etc.
}
