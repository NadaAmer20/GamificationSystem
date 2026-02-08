using GamificationSystem.Shared.Enums;

namespace GamificationSystem.Shared.DTOs
{
    public class AchievementDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Points { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public bool IsUnlocked { get; set; }
        public DateTime? UnlockedAt { get; set; }
        public int Progress { get; set; }
    }
    public class CreateAchievementDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public int Points { get; set; }
        public int Type { get; set; }
        public string? Icon { get; set; }
        public int Order { get; set; }
    }

    public class UpdateAchievementDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public Guid? CategoryId { get; set; }
        public int? Points { get; set; }
        public int? Type { get; set; }
        public string? Icon { get; set; }
        public bool? IsActive { get; set; }
        public int? Order { get; set; }
    }

    public class AchievementRuleDto
    {
        public Guid Id { get; set; }
        public Guid AchievementId { get; set; }
        public string ConditionType { get; set; } = string.Empty;
        public int Threshold { get; set; }
        public string? CustomCondition { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateAchievementRuleDto
    {
        public Guid AchievementId { get; set; }
        public int ConditionType { get; set; }
        public int Threshold { get; set; }
        public string? CustomCondition { get; set; }
    }

    public class UpdateAchievementRuleDto
    {
        public int? ConditionType { get; set; }
        public int? Threshold { get; set; }
        public string? CustomCondition { get; set; }
        public bool? IsActive { get; set; }
    }

    public class UnlockAchievementDto
    {
        public Guid UserId { get; set; }
        public Guid AchievementId { get; set; }
    }
}
