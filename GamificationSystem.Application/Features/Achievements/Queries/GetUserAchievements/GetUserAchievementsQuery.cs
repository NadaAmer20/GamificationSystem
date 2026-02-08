using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Queries.GetUserAchievements;

public record GetUserAchievementsQuery(Guid UserId) : IRequest<List<AchievementDto>>;

public class GetUserAchievementsQueryHandler : IRequestHandler<GetUserAchievementsQuery, List<AchievementDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserAchievementsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<AchievementDto>> Handle(GetUserAchievementsQuery request, CancellationToken cancellationToken)
    {
        // Get all user achievements and filter by user
        var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
        var userAchievements = allUserAchievements.Where(ua => ua.User.Id == request.UserId).ToList();

        if (!userAchievements.Any())
        {
            return new List<AchievementDto>();
        }

        // Get the achievement IDs
        var achievementIds = userAchievements
            .Select(ua => ua.Achievement.Id)
            .ToHashSet();

        // Get all achievements
        var allAchievements = await _unitOfWork.Achievements.GetAllAsync(cancellationToken);
        var unlockedAchievements = allAchievements
            .Where(a => achievementIds.Contains(a.Id))
            .ToList();

        var achievementDtos = _mapper.Map<List<AchievementDto>>(unlockedAchievements);

        var userAchievementDict = userAchievements.ToDictionary(ua => ua.Achievement.Id);

        foreach (var dto in achievementDtos)
        {
            if (userAchievementDict.TryGetValue(dto.Id, out var userAchievement))
            {
                dto.IsUnlocked = true;
                dto.UnlockedAt = userAchievement.UnlockedAt;
                dto.Progress = 100; // Set to 100 since it's unlocked
            }
        }

        return achievementDtos.OrderByDescending(a => a.UnlockedAt).ToList();
    }
}