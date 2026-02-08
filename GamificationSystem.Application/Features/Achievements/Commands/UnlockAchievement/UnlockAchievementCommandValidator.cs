using FluentValidation;

namespace GamificationSystem.Application.Features.Achievements.Commands.UnlockAchievement;

public class UnlockAchievementCommandValidator : AbstractValidator<UnlockAchievementCommand>
{
    public UnlockAchievementCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.AchievementId)
            .NotEmpty().WithMessage("Achievement ID is required");
    }
}
