using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.DeleteAchievement;

public record DeleteAchievementCommand(Guid Id) : IRequest<Unit>;
