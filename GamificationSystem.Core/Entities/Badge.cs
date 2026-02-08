using GamificationSystem.Shared.Enums;
using System.Collections.Generic;

namespace GamificationSystem.Core.Entities
{
    public class Badge : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public BadgeTier Tier { get; set; }
        public string IconUrl { get; set; } = string.Empty;

        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
    }
}
