using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Course : BaseEntity
{
    public required string CourseName { get; set; }
    public List<Teacher> Teachers { get; set; } = new();
    public List<Group> Groups { get; set; } = new List<Group>();
}
