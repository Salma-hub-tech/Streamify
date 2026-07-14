using MediatR;
using Streamfy.Application.Common.Shared;

namespace Streamfy.Application.Features.Auth.Queries.Login;

public record LoginQuery(string Email, string Password) : IRequest<ResultGeneric<LoginResponseDto>>;