using System;

namespace Taleem.Application.DTOs.Finance;

public class ExpenseDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public required string Category { get; set; }
}

public class CreateExpenseDto
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public required string Category { get; set; }
}
