using FluentValidation;

namespace Streamfy.Application.Features.Payments.Queries.GetPaymentHistory;

public class GetPaymentHistoryQueryValidator : AbstractValidator<GetPaymentHistoryQuery>
{
    public GetPaymentHistoryQueryValidator()
    {
        RuleFor(q => q.UserId)
            .NotEmpty().WithMessage("User ID is required.")
            
            .NotEqual(Guid.Empty).WithMessage("User ID must be a valid identifier.");
    }
}