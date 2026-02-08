using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Achievements.Commands.UpdateAchievement;

public class UpdateAchievementCommandHandler : IRequestHandler<UpdateAchievementCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAchievementCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievement = await _unitOfWork.Achievements.GetByIdAsync(request.Id, cancellationToken);
        
        if (achievement == null)
        {
            throw new KeyNotFoundException($"Achievement with ID {request.Id} not found");
        }

        achievement.Name = request.Name;
        achievement.Description = request.Description;
        achievement.Points = request.Points;
        achievement.Icon = request.Icon;
        // Category is a relationship - leave unchanged

        await _unitOfWork.Achievements.UpdateAsync(achievement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
