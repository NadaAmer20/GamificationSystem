using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;

namespace GamificationSystem.Application.Features.Points.Queries.GetUserPointsHistory;

public class GetUserPointsHistoryQueryHandler : IRequestHandler<GetUserPointsHistoryQuery, PointsHistoryDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserPointsHistoryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PointsHistoryDto> Handle(GetUserPointsHistoryQuery request, CancellationToken cancellationToken)
    {
        // Verify user exists
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.UserId} not found");
        }

        // Get all transactions for the user
        var transactions = await _unitOfWork.PointsTransactions.FindAsync(
            pt => pt.UserId == request.UserId,
            cancellationToken);

        var transactionDtos = _mapper.Map<List<PointsTransactionDto>>(transactions.OrderByDescending(t => t.TransactionDate).ToList());

        return new PointsHistoryDto
        {
            Transactions = transactionDtos,
            TotalPoints = user.TotalPoints,
            TotalTransactions = transactionDtos.Count
        };
    }
}
