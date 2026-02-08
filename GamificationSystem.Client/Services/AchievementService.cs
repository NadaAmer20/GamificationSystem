using GamificationSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace GamificationSystem.Client.Services
{
    public class AchievementService : IAchievementService
    {
        private readonly HttpClient _httpClient;

        public AchievementService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<AchievementDto>> GetAchievements()
        {
            return await _httpClient.GetFromJsonAsync<List<AchievementDto>>("api/achievements") ?? new List<AchievementDto>();
        }

        public async Task<int> CreateAchievement(CreateAchievementDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/achievements", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>();
        }
    }
}
