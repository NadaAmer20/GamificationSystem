using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Queries.GetBadgeById;

public class GetBadgeByIdQueryHandler : IRequestHandler<GetBadgeByIdQuery, BadgeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetBadgeByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BadgeDto> Handle(GetBadgeByIdQuery request, CancellationToken cancellationToken)
    {
        var badge = await _unitOfWork.Badges.GetByIdAsync(request.Id, cancellationToken);
        
        if (badge == null)
        {
            throw new KeyNotFoundException($"Badge with ID {request.Id} not found");
        }

        return _mapper.Map<BadgeDto>(badge);
    }
}
