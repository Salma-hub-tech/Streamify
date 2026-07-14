using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
}