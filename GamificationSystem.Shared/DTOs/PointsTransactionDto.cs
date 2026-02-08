using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamificationSystem.Shared.DTOs
{

    public class PointsTransactionDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string? Metadata { get; set; }
    }

    public class AddPointsDto
    {
        public Guid UserId { get; set; }
        public int Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Metadata { get; set; }
    }

    public class PointsHistoryDto
    {
        public List<PointsTransactionDto> Transactions { get; set; } = new();
        public int TotalPoints { get; set; }
        public int TotalTransactions { get; set; }
    }

}
