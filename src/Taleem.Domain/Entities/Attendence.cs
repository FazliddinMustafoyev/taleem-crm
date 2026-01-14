using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Attendence : BaseEntity
{
    public required Student Student { get; set; }
    public required Group Group { get; set; }
    public required DateTime LessonDate { get; set; }

    public bool IsPresent { get; set; }
    public bool IsLate {  get; set; }
}
