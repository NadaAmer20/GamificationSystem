using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Commands.DeleteBadge;

public class DeleteBadgeCommandHandler : IRequestHandler<DeleteBadgeCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBadgeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteBadgeCommand request, CancellationToken cancellationToken)
    {
        var badge = await _unitOfWork.Badges.GetByIdAsync(request.Id, cancellationToken);
        
        if (badge == null)
        {
            throw new KeyNotFoundException($"Badge with ID {request.Id} not found");
        }

        await _unitOfWork.Badges.DeleteAsync(badge, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
