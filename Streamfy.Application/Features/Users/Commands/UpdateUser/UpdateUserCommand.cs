using MediatR;

namespace Streamfy.Application.Features.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, string FullName, string Email) : IRequest<bool>;