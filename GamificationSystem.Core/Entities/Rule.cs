using GamificationSystem.Shared.Enums;

namespace GamificationSystem.Core.Entities
{
    public class Rule : BaseEntity
    {
        public int AchievementId { get; set; }
        public Achievement Achievement { get; set; } = null!;
        public string ConditionType { get; set; } = string.Empty; // e.g., "LoginStreak", "ItemsSubmitted"
        public int RequiredValue { get; set; }
        public string? Metadata { get; set; } // JSON for extra config
    }
}
