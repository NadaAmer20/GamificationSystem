using FluentValidation;

namespace GamificationSystem.Application.Features.Badges.Commands.UpdateBadge;

public class UpdateBadgeCommandValidator : AbstractValidator<UpdateBadgeCommand>
{
    public UpdateBadgeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Badge ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Badge name is required")
            .MaximumLength(200).WithMessage("Badge name cannot exceed 200 characters");

        RuleFor(x => x.Tier)
            .IsInEnum().WithMessage("Invalid badge tier");

        RuleFor(x => x.IconUrl)
            .NotEmpty().WithMessage("Icon URL is required")
            .MaximumLength(500).WithMessage("Icon URL cannot exceed 500 characters");
    }
}
