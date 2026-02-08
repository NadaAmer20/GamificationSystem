using FluentValidation;

namespace GamificationSystem.Application.Features.Points.Commands.AddPoints;

public class AddPointsCommandValidator : AbstractValidator<AddPointsCommand>
{
    public AddPointsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Amount)
            .NotEqual(0).WithMessage("Amount cannot be zero")
            .GreaterThan(-10000).WithMessage("Amount cannot be less than -10000")
            .LessThan(10000).WithMessage("Amount cannot exceed 10000");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason is required")
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");

        RuleFor(x => x.Metadata)
            .MaximumLength(2000).WithMessage("Metadata cannot exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Metadata));
    }
}
