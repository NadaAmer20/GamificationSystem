using System.Collections.Generic;

namespace GamificationSystem.Core.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TotalPoints { get; set; }
        public int Level { get; set; } = 1;
        public DateTime LastActiveAt { get; set; }
        public string? AvatarUrl { get; set; }

        public virtual ICollection<UserAchievement> UserAchievements { get; set; } = new List<UserAchievement>();
        public virtual ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
        public virtual ICollection<PointsTransaction> PointsTransactions { get; set; } = new List<PointsTransaction>();
    }

}
