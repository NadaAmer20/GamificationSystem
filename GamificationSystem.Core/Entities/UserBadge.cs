using System;

namespace GamificationSystem.Core.Entities
{
    public class UserBadge : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid BadgeId { get; set; }
        public DateTime EarnedAt { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual Badge Badge { get; set; } = null!;
    }

}
