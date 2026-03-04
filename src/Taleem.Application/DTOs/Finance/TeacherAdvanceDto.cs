using System;

namespace Taleem.Application.DTOs.Finance;

public class TeacherAdvanceDto
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime AdvanceDate { get; set; }
    public string? Description { get; set; }
}

public class CreateTeacherAdvanceDto
{
    public int TeacherId { get; set; }
    public decimal Amount { get; set; }
    public DateTime AdvanceDate { get; set; }
    public string? Description { get; set; }
}
