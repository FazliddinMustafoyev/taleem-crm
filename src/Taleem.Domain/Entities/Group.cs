using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Group : BaseEntity
{
    public required string GroupName { get; set; }
    public int CourseId { get; set; }
    public required Course Course { get; set; }

    public int TeacherId { get; set; }
    public required Teacher Teacher { get; set; }
    public List<Student> Students { get; set; } = new();
    public  int StudentCount => Students.Count;
    public required DateTime StartDate { get; set; }
    public required DateTime EndDate { get; set; }

}
