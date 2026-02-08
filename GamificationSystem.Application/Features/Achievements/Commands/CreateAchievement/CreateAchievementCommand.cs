using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.CreateAchievement
{
    public record CreateAchievementCommand(CreateAchievementDto AchievementDto) : IRequest<AchievementDto>;

}
