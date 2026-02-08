using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Queries.GetBadgeById;

public record GetBadgeByIdQuery(Guid Id) : IRequest<BadgeDto>;
