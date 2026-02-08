using MediatR;

namespace GamificationSystem.Application.Features.Badges.Commands.DeleteBadge;

public record DeleteBadgeCommand(Guid Id) : IRequest<Unit>;
