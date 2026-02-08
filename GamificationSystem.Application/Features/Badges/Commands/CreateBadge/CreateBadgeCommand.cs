using GamificationSystem.Shared.Enums;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Commands.CreateBadge;

public record CreateBadgeCommand(
    string Name,
    BadgeTier Tier,
    string IconUrl
) : IRequest<Guid>;
