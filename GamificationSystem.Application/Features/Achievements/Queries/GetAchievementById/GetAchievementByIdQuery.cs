using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Queries.GetAchievementById;

public record GetAchievementByIdQuery(Guid Id) : IRequest<AchievementDto>;
