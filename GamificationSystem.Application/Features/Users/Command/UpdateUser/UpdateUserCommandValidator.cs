using FluentValidation;

namespace GamificationSystem.Application.Features.Users.Command.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.UserDto.Username)
            .MaximumLength(50).WithMessage("Username cannot exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.UserDto.Username));

        RuleFor(x => x.UserDto.Email)
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(200).WithMessage("Email cannot exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.UserDto.Email));

        RuleFor(x => x.UserDto.AvatarUrl)
            .MaximumLength(500).WithMessage("Avatar URL cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.UserDto.AvatarUrl));
    }
}
