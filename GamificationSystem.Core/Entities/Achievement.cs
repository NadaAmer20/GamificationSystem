using GamificationSystem.Shared.Enums;
using System.Collections.Generic;

namespace GamificationSystem.Core.Entities
{

    public class Achievement : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public AchievementCategory Category { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public int Points { get; set; }
        public AchievementType Type { get; set; }
        public string? Icon { get; set; }
        public bool IsActive { get; set; } = true;
        public int Order { get; set; }

        public virtual ICollection<AchievementRule> Rules { get; set; } = new List<AchievementRule>();
        public virtual ICollection<UserAchievement> UserAchievements { get; set; } = new List<UserAchievement>();
    }
}
