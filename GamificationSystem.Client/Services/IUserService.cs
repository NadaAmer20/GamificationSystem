using GamificationSystem.Shared.DTOs;

namespace GamificationSystem.Client.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsers();
        Task<UserDto> GetUserById(Guid id);
        Task<Guid> CreateUser(CreateUserDto dto);
        Task UpdateUser(Guid id, UpdateUserDto dto);
        Task DeleteUser(Guid id);
    }
}
