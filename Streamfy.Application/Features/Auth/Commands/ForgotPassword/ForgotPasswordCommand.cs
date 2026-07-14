using MediatR;
using Streamfy.Application.Common.Shared;

public sealed record ForgotPasswordCommand(
    string Email
) : IRequest<Result>;