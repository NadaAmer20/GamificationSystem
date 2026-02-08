using System.Net.Http.Json;
using GamificationSystem.Shared.DTOs;

namespace GamificationSystem.Client.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<UserDto>> GetUsers()
        {
            return await _http.GetFromJsonAsync<List<UserDto>>("api/users") ?? new();
        }

        public async Task<UserDto> GetUserById(Guid id)
        {
            return await _http.GetFromJsonAsync<UserDto>($"api/users/{id}") ?? throw new Exception("User not found");
        }

        public async Task<Guid> CreateUser(CreateUserDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/users", dto);
            return await response.Content.ReadFromJsonAsync<Guid>();
        }

        public async Task UpdateUser(Guid id, UpdateUserDto dto)
        {
            await _http.PutAsJsonAsync($"api/users/{id}", dto);
        }

        public async Task DeleteUser(Guid id)
        {
            await _http.DeleteAsync($"api/users/{id}");
        }
    }
}
