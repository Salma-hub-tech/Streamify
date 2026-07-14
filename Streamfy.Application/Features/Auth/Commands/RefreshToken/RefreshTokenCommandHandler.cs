using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Common.Shared;
using Streamfy.Application.Features.Auth.Queries.Login;

namespace Streamfy.Application.Features.Auth.Commands.RefreshToken;

internal sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ResultGeneric<LoginResponseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtProvider _jwtProvider;

    public RefreshTokenCommandHandler(IApplicationDbContext context, IJwtProvider jwtProvider)
    {
        _context = context;
        _jwtProvider = jwtProvider;
    }

    public async Task<ResultGeneric<LoginResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // استخدام FirstOrDefaultAsync كما هو، وسيعمل بشكل صحيح مع Guid
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken, cancellationToken);

        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return ResultGeneric<LoginResponseDto>.FailureResponse("Session has expired. Please login again.");
        }

        var newAccessToken = _jwtProvider.GenerateToken(user);
        var newRefreshToken = _jwtProvider.GenerateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        user.UpdateRefreshToken(newRefreshToken, expiresAt);

        await _context.SaveChangesAsync(cancellationToken);

        var response = new LoginResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = expiresAt,
            UserId = user.Id, // الآن سيكون من نوع Guid
            Email = user.Email ?? string.Empty, 
            Roles = new[] { user.Role.ToString() }
        };

        return ResultGeneric<LoginResponseDto>.SuccessResponse(response, "Token refreshed successfully.");
    }
}