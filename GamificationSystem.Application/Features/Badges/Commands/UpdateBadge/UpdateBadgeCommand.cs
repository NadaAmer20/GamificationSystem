using GamificationSystem.Shared.Enums;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Commands.UpdateBadge;

public record UpdateBadgeCommand(
    Guid Id,
    string Name,
    BadgeTier Tier,
    string IconUrl
) : IRequest<Unit>;
