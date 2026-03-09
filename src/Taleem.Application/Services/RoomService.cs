using Taleem.Application.DTOs.Room;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Interfaces.Services;
using Taleem.Domain.Entities;

namespace Taleem.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<List<RoomDto>> GetAllAsync()
    {
        var rooms = await _roomRepository.GetAllAsync();
        return rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            Name = r.Name,
            Capacity = r.Capacity,
            Description = r.Description,
            Groups = r.Groups.Select(g => new RoomGroupDto
            {
                Id = g.Id,
                GroupName = g.GroupName,
                StartTime = g.StartTime,
                EndTime = g.EndTime,
                DaysOfWeek = g.DaysOfWeek
            }).ToList()
        }).ToList();
    }

    public async Task<RoomDto?> GetByIdAsync(int id)
    {
        var r = await _roomRepository.GetByIdAsync(id);
        if (r == null) return null;

        return new RoomDto
        {
            Id = r.Id,
            Name = r.Name,
            Capacity = r.Capacity,
            Description = r.Description,
            Groups = r.Groups.Select(g => new RoomGroupDto
            {
                Id = g.Id,
                GroupName = g.GroupName,
                StartTime = g.StartTime,
                EndTime = g.EndTime,
                DaysOfWeek = g.DaysOfWeek
            }).ToList()
        };
    }

    public async Task<RoomDto> CreateAsync(CreateRoomDto dto)
    {
        var room = new Room
        {
            Name = dto.Name,
            Capacity = dto.Capacity,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _roomRepository.AddAsync(room);
        await _roomRepository.SaveChangesAsync();

        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Capacity = room.Capacity,
            Description = room.Description
        };
    }

    public async Task UpdateAsync(int id, UpdateRoomDto dto)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null) throw new Exception("Room not found");

        room.Name = dto.Name;
        room.Capacity = dto.Capacity;
        room.Description = dto.Description;
        room.UpdatedAt = DateTime.UtcNow;

        _roomRepository.Update(room);
        await _roomRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null) throw new Exception("Room not found");

        _roomRepository.Delete(room);
        await _roomRepository.SaveChangesAsync();
    }
}
