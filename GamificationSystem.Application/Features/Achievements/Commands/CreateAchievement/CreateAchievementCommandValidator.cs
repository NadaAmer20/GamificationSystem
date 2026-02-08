using FluentValidation;

namespace GamificationSystem.Application.Features.Achievements.Commands.CreateAchievement;

public class CreateAchievementCommandValidator : AbstractValidator<CreateAchievementCommand>
{
    public CreateAchievementCommandValidator()
    {
        RuleFor(x => x.AchievementDto.Name)
            .NotEmpty().WithMessage("Achievement name is required")
            .MaximumLength(200).WithMessage("Achievement name cannot exceed 200 characters");

        RuleFor(x => x.AchievementDto.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.AchievementDto.Points)
            .GreaterThan(0).WithMessage("Points must be greater than 0")
            .LessThanOrEqualTo(10000).WithMessage("Points cannot exceed 10000");

        RuleFor(x => x.AchievementDto.Icon)
            .NotEmpty().WithMessage("Icon URL is required")
            .MaximumLength(500).WithMessage("Icon URL cannot exceed 500 characters");

        RuleFor(x => x.AchievementDto.Category)
            .IsInEnum().WithMessage("Invalid achievement category");
    }
}
