using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class StudentProgress : BaseEntity
{
    public required Student Student { get; set; }
    public required Group Group { get; set; }
    public int Score { get; set; }         
    public string? Comment { get; set; }
}
