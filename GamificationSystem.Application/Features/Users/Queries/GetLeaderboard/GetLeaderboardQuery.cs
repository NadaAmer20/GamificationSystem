using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Users.Queries.GetLeaderboard;

public record GetLeaderboardQuery(int Top = 10) : IRequest<List<UserLeaderboardDto>>;

public class GetLeaderboardQueryHandler : IRequestHandler<GetLeaderboardQuery, List<UserLeaderboardDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetLeaderboardQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<UserLeaderboardDto>> Handle(GetLeaderboardQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);

        var leaderboard = users
            .OrderByDescending(u => u.TotalPoints)
            .Take(request.Top)
            .Select((u, index) =>
            {
                var dto = _mapper.Map<UserLeaderboardDto>(u);
                dto.Rank = index + 1;
                return dto;
            })
            .ToList();

        return leaderboard;
    }
}