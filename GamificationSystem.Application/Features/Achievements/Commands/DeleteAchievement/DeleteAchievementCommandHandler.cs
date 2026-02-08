using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.DeleteAchievement;

public class DeleteAchievementCommandHandler : IRequestHandler<DeleteAchievementCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAchievementCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievement = await _unitOfWork.Achievements.GetByIdAsync(request.Id, cancellationToken);
        
        if (achievement == null)
        {
            throw new KeyNotFoundException($"Achievement with ID {request.Id} not found");
        }

        await _unitOfWork.Achievements.DeleteAsync(achievement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
