using AutoMapper;
using GamificationSystem.Core.Interfaces;
using GamificationSystem.Shared.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamificationSystem.Application.Features.Users.Command.UpdateUser
{
    public record UpdateUserCommand(Guid UserId, UpdateUserDto UserDto) : IRequest<UserDto>;

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

            if (!string.IsNullOrWhiteSpace(request.UserDto.Username))
                user.Username = request.UserDto.Username;

            if (!string.IsNullOrWhiteSpace(request.UserDto.Email))
                user.Email = request.UserDto.Email;

            if (!string.IsNullOrWhiteSpace(request.UserDto.AvatarUrl))
                user.AvatarUrl = request.UserDto.AvatarUrl;

            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UserDto>(user);
        }
    }
}