using FluentValidation;

namespace Streamfy.Application.Features.Subscriptions.Commands.CreateSubscription;

public sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator()
    {
        RuleFor(x => x.PlanId).GreaterThan(0).WithMessage("Valid Plan ID is required.");
    }
}