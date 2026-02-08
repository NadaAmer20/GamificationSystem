using System.Net.Http.Json;
using GamificationSystem.Shared.DTOs;

namespace GamificationSystem.Client.Services
{
    public class LeaderboardService : ILeaderboardService
    {
        private readonly HttpClient _http;

        public LeaderboardService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<UserLeaderboardDto>> GetLeaderboard(int top = 10)
        {
            return await _http.GetFromJsonAsync<List<UserLeaderboardDto>>($"api/users/leaderboard?top={top}") ?? new();
        }
    }
}
