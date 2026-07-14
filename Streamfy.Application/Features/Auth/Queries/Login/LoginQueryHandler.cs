using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Common.Shared;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Auth.Queries.Login;

internal sealed class LoginQueryHandler : IRequestHandler<LoginQuery, ResultGeneric<LoginResponseDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtProvider _jwtProvider;
    private readonly ILogger<LoginQueryHandler> _logger;

    public LoginQueryHandler(
        UserManager<User> userManager,
        IJwtProvider jwtProvider,
        ILogger<LoginQueryHandler> logger)
    {
        _userManager = userManager;
        _jwtProvider = jwtProvider;
        _logger = logger;
    }

    public async Task<ResultGeneric<LoginResponseDto>> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Login attempt started for email: {Email}", request.Email);

        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            _logger.LogWarning("Login failed for email: {Email} - Invalid credentials", request.Email);
            return ResultGeneric<LoginResponseDto>.FailureResponse("Invalid email or password.");
        }

        if (!user.EmailConfirmed)
        {
            _logger.LogWarning("Login failed for email: {Email} - Email not confirmed", request.Email);

            return ResultGeneric<LoginResponseDto>.FailureResponse(
                "Please verify your email before logging in.");
        }

        var roles = new[]
        {
    user.Role.ToString()
};
        var accessToken = _jwtProvider.GenerateToken(user);
        var refreshToken = _jwtProvider.GenerateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        user.UpdateRefreshToken(refreshToken, expiresAt);

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            _logger.LogError("Failed to update refresh token for user {Email}", user.Email);

            return ResultGeneric<LoginResponseDto>.FailureResponse(
                "Something went wrong. Please try again.");
        }
        var response = new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email,
            Roles = roles.ToArray()
        };

        _logger.LogInformation("User {Email} logged in successfully.", user.Email);

        return ResultGeneric<LoginResponseDto>.SuccessResponse(response, "Login successful.");
    }
}