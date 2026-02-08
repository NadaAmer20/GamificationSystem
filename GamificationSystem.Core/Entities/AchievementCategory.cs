using System.Collections.Generic;

namespace GamificationSystem.Core.Entities
{
    public class AchievementCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();
    }
}
