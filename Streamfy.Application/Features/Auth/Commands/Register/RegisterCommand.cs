using MediatR;
using Streamfy.Application.Common.Shared;

namespace Streamfy.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string Password
) : IRequest<ResultGeneric<Guid>>;