using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Queries.GetAllBadges;

public record GetAllBadgesQuery : IRequest<List<BadgeDto>>;
