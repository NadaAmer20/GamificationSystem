using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Queries.GetAllBadges;

public class GetAllBadgesQueryHandler : IRequestHandler<GetAllBadgesQuery, List<BadgeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBadgesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<BadgeDto>> Handle(GetAllBadgesQuery request, CancellationToken cancellationToken)
    {
        var badges = await _unitOfWork.Badges.GetAllAsync(cancellationToken);
        return _mapper.Map<List<BadgeDto>>(badges.OrderBy(b => b.Tier).ToList());
    }
}
