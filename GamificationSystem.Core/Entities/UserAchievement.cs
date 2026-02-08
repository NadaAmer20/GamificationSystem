using System;

namespace GamificationSystem.Core.Entities
{
    public class UserAchievement : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid AchievementId { get; set; }
        public DateTime UnlockedAt { get; set; }
        public int Progress { get; set; }
        public bool IsCompleted { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual Achievement Achievement { get; set; } = null!;
    }

}
