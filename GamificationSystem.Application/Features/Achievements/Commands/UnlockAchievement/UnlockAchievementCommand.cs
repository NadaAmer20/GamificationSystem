using GamificationSystem.Core.Entities;
using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.UnlockAchievement;

public record UnlockAchievementCommand(Guid UserId, Guid AchievementId) : IRequest<Unit>;

public class UnlockAchievementCommandHandler : IRequestHandler<UnlockAchievementCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UnlockAchievementCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UnlockAchievementCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

        var achievement = await _unitOfWork.Achievements.GetByIdAsync(request.AchievementId, cancellationToken);
        if (achievement == null)
            throw new KeyNotFoundException($"Achievement with ID {request.AchievementId} not found.");

        var allUserAchievements = await _unitOfWork.UserAchievements.GetAllAsync(cancellationToken);
        var existingUnlock = allUserAchievements.FirstOrDefault(
            ua => ua.User.Id == request.UserId && ua.Achievement.Id == request.AchievementId);

        if (existingUnlock != null)
            throw new InvalidOperationException("Achievement already unlocked.");

        var userAchievement = new UserAchievement
        {
            User = user,
            UserId =Guid.Empty,  
            Achievement = achievement,
            AchievementId = Guid.Empty,  
            UnlockedAt = DateTime.UtcNow
        };

        await _unitOfWork.UserAchievements.AddAsync(userAchievement, cancellationToken);

        var pointsTransaction = new PointsTransaction
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Amount = achievement.Points,
            Reason = $"Unlocked achievement: {achievement.Name}",
            TransactionDate = DateTime.UtcNow
        };

        await _unitOfWork.PointsTransactions.AddAsync(pointsTransaction, cancellationToken);

        user.TotalPoints += achievement.Points;
        user.Level = CalculateLevel(user.TotalPoints);
        user.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private int CalculateLevel(int points)
    {
        return (points / 100) + 1;
    }
}