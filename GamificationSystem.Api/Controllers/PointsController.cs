using GamificationSystem.Application.Features.Points.Commands.AddPoints;
using GamificationSystem.Application.Features.Points.Queries.GetUserPointsHistory;
using GamificationSystem.Shared.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GamificationSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PointsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PointsController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("add")]
    public async Task<ActionResult<Guid>> AddPoints([FromBody] AddPointsCommand command)
    {
        var transactionId = await _mediator.Send(command);
        return Ok(new { TransactionId = transactionId, Message = "Points added successfully" });
    }


    [HttpGet("history/{userId}")]
    public async Task<ActionResult<PointsHistoryDto>> GetPointsHistory(Guid userId)
    {
        var history = await _mediator.Send(new GetUserPointsHistoryQuery(userId));
        return Ok(history);
    }
}
