using GamificationSystem.Shared.DTOs;

namespace GamificationSystem.Client.Services
{
    public interface IBadgeService
    {
        Task<List<BadgeDto>> GetBadges();
        Task<BadgeDto> GetBadgeById(Guid id);
        Task<Guid> CreateBadge(CreateBadgeDto dto);
        Task UpdateBadge(Guid id, BadgeDto dto);
        Task DeleteBadge(Guid id);
    }
}
