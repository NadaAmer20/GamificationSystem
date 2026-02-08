using GamificationSystem.Core.Entities;
using GamificationSystem.Core.Interfaces;
using MediatR;

namespace GamificationSystem.Application.Features.Badges.Commands.CreateBadge;

public class CreateBadgeCommandHandler : IRequestHandler<CreateBadgeCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateBadgeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateBadgeCommand request, CancellationToken cancellationToken)
    {
        var badge = new Badge
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Tier = request.Tier,
            IconUrl = request.IconUrl
        };

        await _unitOfWork.Badges.AddAsync(badge, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return badge.Id;
    }
}
