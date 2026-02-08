using GamificationSystem.Core.Entities;
using GamificationSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace GamificationSystem.Application.Services;

public class RuleEngineService : IRuleEngineService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RuleEngineService> _logger;

    public RuleEngineService(IUnitOfWork unitOfWork, ILogger<RuleEngineService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task EvaluateRulesForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found for rule evaluation", userId);
                return;
            }

            var achievements = await _unitOfWork.Achievements.GetAllAsync(cancellationToken);
            var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
            var userAchievements = allUserAchievements.Where(ua => ua.User.Id == userId).ToList();

            var unlockedAchievementIds = userAchievements
                .Select(ua => ua.Achievement.Id)
                .ToHashSet();

            foreach (var achievement in achievements)
            {
                if (unlockedAchievementIds.Contains(achievement.Id))
                    continue;

                bool shouldUnlock = user.TotalPoints >= achievement.Points;

                if (shouldUnlock)
                {
                    await UnlockAchievementAsync(userId, achievement.Id, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating rules for user {UserId}", userId);
            throw;
        }
    }

    public async Task<bool> EvaluateAchievementRulesAsync(Guid userId, Guid achievementId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found", userId);
                return false;
            }

            var achievement = await _unitOfWork.Achievements.GetByIdAsync(achievementId, cancellationToken);
            if (achievement == null)
            {
                _logger.LogWarning("Achievement {AchievementId} not found", achievementId);
                return false;
            }

            return user.TotalPoints >= achievement.Points;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating achievement rules for user {UserId}, achievement {AchievementId}", userId, achievementId);
            return false;
        }
    }

    public async Task EvaluatePointsRulesAsync(Guid userId, int currentPoints, CancellationToken cancellationToken = default)
    {
        try
        {
            var achievements = await _unitOfWork.Achievements.GetAllAsync(cancellationToken);
            var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
            var userAchievements = allUserAchievements.Where(ua => ua.User.Id == userId).ToList();
            var unlockedIds = userAchievements.Select(ua => ua.Achievement.Id).ToHashSet();

            foreach (var achievement in achievements)
            {
                if (currentPoints >= achievement.Points && !unlockedIds.Contains(achievement.Id))
                {
                    await UnlockAchievementAsync(userId, achievement.Id, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating points rules for user {UserId}", userId);
            throw;
        }
    }

    public async Task EvaluateLevelRulesAsync(Guid userId, int currentLevel, CancellationToken cancellationToken = default)
    {
        try
        {
            var achievements = await _unitOfWork.Achievements.GetAllAsync(cancellationToken);
            var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
            var userAchievements = allUserAchievements.Where(ua => ua.User.Id == userId).ToList();
            var unlockedIds = userAchievements.Select(ua => ua.Achievement.Id).ToHashSet();

            foreach (var achievement in achievements)
            {
                int requiredLevel = achievement.Points / 100;
                if (currentLevel >= requiredLevel && !unlockedIds.Contains(achievement.Id))
                {
                    await UnlockAchievementAsync(userId, achievement.Id, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating level rules for user {UserId}", userId);
            throw;
        }
    }

    private async Task UnlockAchievementAsync(Guid userId, Guid achievementId, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            var achievement = await _unitOfWork.Achievements.GetByIdAsync(achievementId, cancellationToken);

            if (user == null || achievement == null)
            {
                _logger.LogWarning("Cannot unlock achievement - User or Achievement not found");
                return;
            }

            var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
            var existing = allUserAchievements.FirstOrDefault(ua => 
                ua.User.Id == userId && ua.Achievement.Id == achievementId);

            if (existing == null)
            {
                var newUserAchievement = new UserAchievement
                {
                    User = user,
                    UserId = Guid.Empty, 
                    Achievement = achievement,
                    AchievementId = Guid.Empty,  
                    UnlockedAt = DateTime.UtcNow
                };

                await _unitOfWork.UserAchievements.AddAsync(newUserAchievement, cancellationToken);

                _logger.LogInformation("Created and unlocked achievement {AchievementId} for user {UserId}", achievementId, userId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unlocking achievement {AchievementId} for user {UserId}", achievementId, userId);
            throw;
        }
    }
}
