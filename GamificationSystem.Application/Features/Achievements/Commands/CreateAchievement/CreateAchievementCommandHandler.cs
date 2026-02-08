using AutoMapper;
using GamificationSystem.Core.Entities;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.CreateAchievement;

public class CreateAchievementCommandHandler : IRequestHandler<CreateAchievementCommand, AchievementDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateAchievementCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AchievementDto> Handle(CreateAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievement = _mapper.Map<Achievement>(request.AchievementDto);
        achievement.Id = Guid.NewGuid();
        achievement.CreatedAt = DateTime.UtcNow;
        await _unitOfWork.Achievements.AddAsync(achievement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AchievementDto>(achievement);
    }
}