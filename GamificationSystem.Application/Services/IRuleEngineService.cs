using GamificationSystem.Core.Entities;

namespace GamificationSystem.Application.Services;

/// <summary>
/// Service for evaluating rules and automatically unlocking achievements
/// </summary>
public interface IRuleEngineService
{
    /// <summary>
    /// Evaluate all rules for a user and auto-unlock achievements
    /// </summary>
    Task EvaluateRulesForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Evaluate a specific achievement's rules for a user
    /// </summary>
    Task<bool> EvaluateAchievementRulesAsync(Guid userId, Guid achievementId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Evaluate rules based on user points
    /// </summary>
    Task EvaluatePointsRulesAsync(Guid userId, int currentPoints, CancellationToken cancellationToken = default);

    /// <summary>
    /// Evaluate rules based on user level
    /// </summary>
    Task EvaluateLevelRulesAsync(Guid userId, int currentLevel, CancellationToken cancellationToken = default);
}
