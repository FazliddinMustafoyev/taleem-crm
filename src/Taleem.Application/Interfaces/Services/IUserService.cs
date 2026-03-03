using Taleem.Application.DTOs.User;

namespace Taleem.Application.Interfaces.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task DeleteAsync(int id);
    Task<UserDto?> LoginAsync(LoginDto dto);
}
