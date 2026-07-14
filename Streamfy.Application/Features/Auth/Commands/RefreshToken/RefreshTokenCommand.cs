using MediatR;
using Streamfy.Application.Common.Shared;
using Streamfy.Application.Features.Auth.Queries.Login;

namespace Streamfy.Application.Features.Auth.Commands.RefreshToken;

public record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public record RefreshTokenCommand(string RefreshToken) : IRequest<ResultGeneric<LoginResponseDto>>;
public class RefreshTokenResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public TokenResponse? Data { get; set; }

    public static RefreshTokenResult Failed(string message) => new() { Success = false, Message = message };
    public static RefreshTokenResult Succeeded(TokenResponse data) => new() { Success = true, Data = data };
}