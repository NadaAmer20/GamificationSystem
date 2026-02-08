using GamificationSystem.Shared.DTOs;
using GamificationSystem.Application.Features.Achievements.Commands.CreateAchievement;
using GamificationSystem.Application.Features.Achievements.Commands.UnlockAchievement;
using GamificationSystem.Application.Features.Achievements.Commands.UpdateAchievement;
using GamificationSystem.Application.Features.Achievements.Commands.DeleteAchievement;
using GamificationSystem.Application.Features.Achievements.Queries.GetAchievements;
using GamificationSystem.Application.Features.Achievements.Queries.GetUserAchievements;
using GamificationSystem.Application.Features.Achievements.Queries.GetAchievementById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GamificationSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AchievementsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AchievementsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<ActionResult<List<AchievementDto>>> Get()
        {
            var dtos = await _mediator.Send(new GetAchievementsQuery());
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AchievementDto>> GetById(Guid id)
        {
            var achievement = await _mediator.Send(new GetAchievementByIdQuery(id));
            return Ok(achievement);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<AchievementDto>>> GetUserAchievements(Guid userId)
        {
            var achievements = await _mediator.Send(new GetUserAchievementsQuery(userId));
            return Ok(achievements);
        }

        [HttpPost]
        public async Task<ActionResult<AchievementDto>> Post([FromBody] CreateAchievementDto dto)
        {
            var result = await _mediator.Send(new CreateAchievementCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("unlock")]
        public async Task<ActionResult> UnlockAchievement([FromBody] UnlockAchievementCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { Message = "Achievement unlocked successfully" });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateAchievementCommand command)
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
            await _mediator.Send(new DeleteAchievementCommand(id));
            return NoContent();
        }
    }
}
