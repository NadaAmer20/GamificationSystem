using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Queries.GetAchievements;

public record GetAchievementsQuery(Guid? UserId = null) : IRequest<List<AchievementDto>>;

public class GetAchievementsQueryHandler : IRequestHandler<GetAchievementsQuery, List<AchievementDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAchievementsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<AchievementDto>> Handle(GetAchievementsQuery request, CancellationToken cancellationToken)
    {
        var achievements = await _unitOfWork.Achievements.GetAllAsync(cancellationToken);
        var achievementDtos = _mapper.Map<List<AchievementDto>>(achievements);

        if (request.UserId.HasValue)
        {
            // UserAchievement uses int IDs, so we need to get all and filter
            var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
            var userAchievements = allUserAchievements.Where(ua => ua.User.Id == request.UserId.Value).ToList();

            var unlockedAchievementIds = userAchievements
                .Select(ua => ua.Achievement.Id)
                .ToHashSet();

            var userAchievementDict = userAchievements.ToDictionary(ua => ua.Achievement.Id);

            foreach (var dto in achievementDtos)
            {
                if (userAchievementDict.TryGetValue(dto.Id, out var userAchievement))
                {
                    dto.IsUnlocked = true;
                    dto.UnlockedAt = userAchievement.UnlockedAt;
                    dto.Progress = 100; // UserAchievement doesn't have Progress field, so set to 100 if unlocked
                }
            }
        }

        return achievementDtos.OrderBy(a => a.Type).ThenBy(a => a.Category).ToList();
    }
}