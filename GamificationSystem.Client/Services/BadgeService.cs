using System.Net.Http.Json;
using GamificationSystem.Shared.DTOs;

namespace GamificationSystem.Client.Services
{
    public class BadgeService : IBadgeService
    {
        private readonly HttpClient _http;

        public BadgeService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<BadgeDto>> GetBadges()
        {
            return await _http.GetFromJsonAsync<List<BadgeDto>>("api/badges") ?? new();
        }

        public async Task<BadgeDto> GetBadgeById(Guid id)
        {
            return await _http.GetFromJsonAsync<BadgeDto>($"api/badges/{id}") ?? throw new Exception("Badge not found");
        }

        public async Task<Guid> CreateBadge(CreateBadgeDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/badges", dto);
            return await response.Content.ReadFromJsonAsync<Guid>();
        }

        public async Task UpdateBadge(Guid id, BadgeDto dto)
        {
            await _http.PutAsJsonAsync($"api/badges/{id}", dto);
        }

        public async Task DeleteBadge(Guid id)
        {
            await _http.DeleteAsync($"api/badges/{id}");
        }
    }
}
