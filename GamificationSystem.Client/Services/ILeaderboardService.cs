using GamificationSystem.Shared.DTOs;

namespace GamificationSystem.Client.Services
{
    public interface ILeaderboardService
    {
        Task<List<UserLeaderboardDto>> GetLeaderboard(int top = 10);
    }
}
