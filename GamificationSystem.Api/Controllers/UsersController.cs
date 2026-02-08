using GamificationSystem.Application.Features.Users.Command.CreateUser;
using GamificationSystem.Application.Features.Users.Command.UpdateUser;
using GamificationSystem.Application.Features.Users.Command.DeleteUser;
using GamificationSystem.Application.Features.Users.Queries.GetAllUsers;
using GamificationSystem.Application.Features.Users.Queries.GetUserById;
using GamificationSystem.Application.Features.Users.Queries.GetLeaderboard;
using GamificationSystem.Shared.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GamificationSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        var users = await _mediator.Send(new GetAllUsersQuery());
        return Ok(users);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        return Ok(user);
    }


    [HttpGet("leaderboard")]
    public async Task<ActionResult<List<UserDto>>> GetLeaderboard([FromQuery] int top = 10)
    {
        var leaderboard = await _mediator.Send(new GetLeaderboardQuery(top));
        return Ok(leaderboard);
    }
    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto dto)
    {
        var result = await _mediator.Send(new CreateUserCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateUserDto userDto)
    { 
        await _mediator.Send(new UpdateUserCommand(id, userDto));
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteUserCommand(id));
        return NoContent();
    }
}
