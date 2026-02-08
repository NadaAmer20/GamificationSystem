using GamificationSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GamificationSystem.Client.Services
{
    public interface IAchievementService
    {
        Task<List<AchievementDto>> GetAchievements();
        Task<int> CreateAchievement(CreateAchievementDto dto);
    }
}
