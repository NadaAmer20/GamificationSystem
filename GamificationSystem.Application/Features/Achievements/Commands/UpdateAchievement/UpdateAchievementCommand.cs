using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.UpdateAchievement;

public record UpdateAchievementCommand(
    Guid Id,
    string Name,
    string Description,
    int Points,
    string Icon
) : IRequest<Unit>;
