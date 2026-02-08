using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Points.Queries.GetUserPointsHistory;

public record GetUserPointsHistoryQuery(Guid UserId) : IRequest<PointsHistoryDto>;
