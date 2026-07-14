using MediatR;
using Streamfy.Application.Common.Shared;

namespace Streamfy.Application.Features.Auth.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string Token,
    string NewPassword
) : IRequest<ResultGeneric<bool>>;