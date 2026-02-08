using GamificationSystem.Application.Features.Badges.Commands.CreateBadge;
using GamificationSystem.Application.Features.Badges.Commands.DeleteBadge;
using GamificationSystem.Application.Features.Badges.Commands.UpdateBadge;
using GamificationSystem.Application.Features.Badges.Queries.GetAllBadges;
using GamificationSystem.Application.Features.Badges.Queries.GetBadgeById;
using GamificationSystem.Shared.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GamificationSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BadgesController : ControllerBase
{
    private readonly IMediator _mediator;

    public BadgesController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet]
    public async Task<ActionResult<List<BadgeDto>>> GetAll()
    {
        var badges = await _mediator.Send(new GetAllBadgesQuery());
        return Ok(badges);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BadgeDto>> GetById(Guid id)
    {
        var badge = await _mediator.Send(new GetBadgeByIdQuery(id));
        return Ok(badge);
    }


    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateBadgeCommand command)
    {
        var badgeId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = badgeId }, new { BadgeId = badgeId });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateBadgeCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch");
        }

        await _mediator.Send(command);
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteBadgeCommand(id));
        return NoContent();
    }
}
