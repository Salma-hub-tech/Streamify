using FluentValidation;

namespace Streamfy.Application.Features.Payments.Commands.ProcessPayment;

public class CreatePaymentCommandValidator
    : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(v => v.SubscriptionId)
            .GreaterThan(0)
            .WithMessage("Subscription ID is required.");
    }
}