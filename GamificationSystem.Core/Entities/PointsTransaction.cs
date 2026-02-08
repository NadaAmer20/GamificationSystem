using System;

namespace GamificationSystem.Core.Entities
{
    public class PointsTransaction : BaseEntity
    {
        public Guid UserId { get; set; }
        public int Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string? Metadata { get; set; }

        public virtual User User { get; set; } = null!;
    }

}
