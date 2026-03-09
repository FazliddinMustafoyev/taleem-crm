using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Room : BaseEntity
{
    public required string Name { get; set; }
    public int Capacity { get; set; }
    public string? Description { get; set; }
    public List<Group> Groups { get; set; } = new();
}
