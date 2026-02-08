using GamificationSystem.Core.Entities;
using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Points.Commands.AddPoints;

public class AddPointsCommandHandler : IRequestHandler<AddPointsCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddPointsCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(AddPointsCommand request, CancellationToken cancellationToken)
    {
        // Verify user exists
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.UserId} not found");
        }

        // Create points transaction
        var transaction = new PointsTransaction
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Amount = request.Amount,
            Reason = request.Reason,
            Metadata = request.Metadata,
            TransactionDate = DateTime.UtcNow
        };

        await _unitOfWork.PointsTransactions.AddAsync(transaction, cancellationToken);

        // Update user's total points
        user.TotalPoints += request.Amount;
        await _unitOfWork.Users.UpdateAsync(user, cancellationToken);

        // Update user level based on points
        UpdateUserLevel(user);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return transaction.Id;
    }

    private void UpdateUserLevel(User user)
    {
        // Simple level calculation: 100 points per level
        int newLevel = (user.TotalPoints / 100) + 1;
        if (newLevel > user.Level)
        {
            user.Level = newLevel;
        }
    }
}
