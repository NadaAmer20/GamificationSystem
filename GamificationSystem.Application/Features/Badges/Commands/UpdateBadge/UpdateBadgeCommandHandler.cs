using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Commands.UpdateBadge;

public class UpdateBadgeCommandHandler : IRequestHandler<UpdateBadgeCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBadgeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateBadgeCommand request, CancellationToken cancellationToken)
    {
        var badge = await _unitOfWork.Badges.GetByIdAsync(request.Id, cancellationToken);
        
        if (badge == null)
        {
            throw new KeyNotFoundException($"Badge with ID {request.Id} not found");
        }

        badge.Name = request.Name;
        badge.Tier = request.Tier;
        badge.IconUrl = request.IconUrl;

        await _unitOfWork.Badges.UpdateAsync(badge, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
