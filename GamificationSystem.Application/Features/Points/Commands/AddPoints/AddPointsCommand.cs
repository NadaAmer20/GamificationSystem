using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Points.Commands.AddPoints;

public record AddPointsCommand(
    Guid UserId,
    int Amount,
    string Reason,
    string? Metadata = null
) : IRequest<Guid>;
