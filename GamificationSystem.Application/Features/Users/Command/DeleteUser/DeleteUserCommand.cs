using MediatR;

namespace GamificationSystem.Application.Features.Users.Command.DeleteUser;

public record DeleteUserCommand(Guid Id) : IRequest<Unit>;
