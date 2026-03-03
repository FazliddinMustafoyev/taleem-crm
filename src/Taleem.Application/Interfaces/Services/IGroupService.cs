using Taleem.Application.DTOs.Group;

namespace Taleem.Application.Interfaces.Services;

public interface IGroupService
{
    Task<List<GroupDto>> GetAllAsync();
    Task<GroupDto?> GetByIdAsync(int id);
    Task<GroupDto> CreateAsync(CreateGroupDto dto);
    Task UpdateAsync(int id, UpdateGroupDto dto);
    Task DeleteAsync(int id);
}
