using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamificationSystem.Shared.DTOs
{
    public class BadgeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Tier { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int RequiredPoints { get; set; }
        public bool IsEarned { get; set; }
        public DateTime? EarnedAt { get; set; }
    }

    public class CreateBadgeDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Tier { get; set; }
        public string? Icon { get; set; }
        public int RequiredPoints { get; set; }
    }

    public class UpdateBadgeDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Tier { get; set; }
        public string? Icon { get; set; }
        public int? RequiredPoints { get; set; }
        public bool? IsActive { get; set; }
    }
}
