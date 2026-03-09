namespace Taleem.Application.DTOs.Room;

public class RoomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int Capacity { get; set; }
    public string? Description { get; set; }
    public List<RoomGroupDto> Groups { get; set; } = new();
}

public class RoomGroupDto
{
    public int Id { get; set; }
    public string GroupName { get; set; } = default!;
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? DaysOfWeek { get; set; }
}

public class CreateRoomDto
{
    public string Name { get; set; } = default!;
    public int Capacity { get; set; }
    public string? Description { get; set; }
}

public class UpdateRoomDto : CreateRoomDto
{
}
