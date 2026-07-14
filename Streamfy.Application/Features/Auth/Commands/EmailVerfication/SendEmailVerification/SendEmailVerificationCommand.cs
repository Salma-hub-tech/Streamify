using MediatR;
using Streamfy.Application.Common.Shared;

namespace Streamfy.Application.Features.Auth.Commands.SendEmailVerification;

public sealed record SendEmailVerificationCommand(
    string Email
) : IRequest<Result>;