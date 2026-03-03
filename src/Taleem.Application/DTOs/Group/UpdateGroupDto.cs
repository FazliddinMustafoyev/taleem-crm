namespace Taleem.Application.DTOs.Group;

public class UpdateGroupDto
{
    public string GroupName { get; set; } = default!;
    public int CourseId { get; set; }
    public int TeacherId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
