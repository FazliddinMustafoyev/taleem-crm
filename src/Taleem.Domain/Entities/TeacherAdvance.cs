using System;
using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class TeacherAdvance : BaseEntity
{
    public int TeacherId { get; set; }
    public required Teacher Teacher { get; set; }
    public decimal Amount { get; set; }
    public required DateTime AdvanceDate { get; set; }
    public string? Description { get; set; }
}
