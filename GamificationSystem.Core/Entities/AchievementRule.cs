using GamificationSystem.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamificationSystem.Core.Entities
{

    public class AchievementRule : BaseEntity
    {
        public Guid AchievementId { get; set; }
        public ConditionType ConditionType { get; set; }
        public int Threshold { get; set; }
        public string? CustomCondition { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Achievement Achievement { get; set; } = null!;
    }

}
