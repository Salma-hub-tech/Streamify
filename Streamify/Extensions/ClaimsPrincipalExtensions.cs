using System.Security.Claims;

namespace Streamfy.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(value))
            throw new UnauthorizedAccessException("User id not found.");

        return Guid.Parse(value);
    }
}