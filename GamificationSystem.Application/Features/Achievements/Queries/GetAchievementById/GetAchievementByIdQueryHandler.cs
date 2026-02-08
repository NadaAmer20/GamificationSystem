using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Queries.GetAchievementById;

public class GetAchievementByIdQueryHandler : IRequestHandler<GetAchievementByIdQuery, AchievementDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAchievementByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AchievementDto> Handle(GetAchievementByIdQuery request, CancellationToken cancellationToken)
    {
        var achievement = await _unitOfWork.Achievements.GetByIdAsync(request.Id, cancellationToken);
        
        if (achievement == null)
        {
            throw new KeyNotFoundException($"Achievement with ID {request.Id} not found");
        }

        return _mapper.Map<AchievementDto>(achievement);
    }
}
