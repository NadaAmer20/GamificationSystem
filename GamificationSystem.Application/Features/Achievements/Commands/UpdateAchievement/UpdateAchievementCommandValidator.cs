using FluentValidation;

namespace GamificationSystem.Application.Features.Achievements.Commands.UpdateAchievement;

public class UpdateAchievementCommandValidator : AbstractValidator<UpdateAchievementCommand>
{
    public UpdateAchievementCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Achievement ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Achievement name is required")
            .MaximumLength(200).WithMessage("Achievement name cannot exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Points)
            .GreaterThan(0).WithMessage("Points must be greater than 0")
            .LessThanOrEqualTo(10000).WithMessage("Points cannot exceed 10000");

        RuleFor(x => x.Icon)
            .NotEmpty().WithMessage("Icon is required")
            .MaximumLength(500).WithMessage("Icon cannot exceed 500 characters");
    }
}
