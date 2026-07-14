using FluentValidation;

namespace Streamfy.Application.Features.Auth.Commands.SendEmailVerification;

public class SendEmailVerificationCommandValidator
    : AbstractValidator<SendEmailVerificationCommand>
{
    public SendEmailVerificationCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
    }
}