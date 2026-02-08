using GamificationSystem.Core.Entities;
using System;
using System.Threading.Tasks;

namespace GamificationSystem.Core.Interfaces
{


    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Achievement> Achievements { get; }
        IRepository<Badge> Badges { get; }
        IRepository<AchievementRule> AchievementRules { get; }
        IRepository<UserAchievement> UserAchievements { get; }
        IRepository<UserBadge> UserBadges { get; }
        IRepository<PointsTransaction> PointsTransactions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
