using MediatR;

namespace Streamfy.Application.Features.Auth.Commands.ConfirmEmail;

public sealed record ConfirmEmailCommand(
    string Email,
    string Token
) : IRequest;