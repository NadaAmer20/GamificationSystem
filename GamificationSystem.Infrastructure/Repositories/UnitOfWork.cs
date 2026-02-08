using GamificationSystem.Core.Entities;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Infrastructure.Data;
using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;

namespace GamificationSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private Hashtable? _repositories;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<User> Users => Repository<User>();
        public IRepository<Achievement> Achievements => Repository<Achievement>();
        public IRepository<Badge> Badges => Repository<Badge>();
        public IRepository<AchievementRule> AchievementRules => Repository<AchievementRule>();
        public IRepository<UserAchievement> UserAchievements => Repository<UserAchievement>();
        public IRepository<UserBadge> UserBadges => Repository<UserBadge>();
        public IRepository<PointsTransaction> PointsTransactions => Repository<PointsTransaction>();

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_context.Database.CurrentTransaction != null)
                await _context.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_context.Database.CurrentTransaction != null)
                await _context.Database.RollbackTransactionAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public IRepository<T> Repository<T>() where T : class
        {
            if (_repositories == null)
                _repositories = new Hashtable();

            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IRepository<T>)_repositories[type]!;
        }
    }
}
