using Microsoft.AspNetCore.Identity;
using Streamfy.Domain.Common;
using Streamfy.Domain.Enums;
using Streamfy.Domain.Entities;

namespace Streamfy.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string FullName { get; private set; } = string.Empty;
    public string? ProfileImageUrl { get; private set; }
    public UserRole Role { get; private set; }

    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiryTime { get; private set; }

    // Navigation Properties
    public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();
    public ICollection<Review> Reviews { get; private set; } = new List<Review>();
    public AdminWallet? AdminWallet { get; private set; }

    private User()
    {
    }
    public User(string fullName, string email, string userName, UserRole role)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        UserName = userName; 
        Role = role;
    }

    public void UpdateProfile(string fullName, string? profileImageUrl)
    {
        FullName = fullName;
        ProfileImageUrl = profileImageUrl;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiryTime = null;
    }

    public void UpdateRefreshToken(string refreshToken, DateTime expiryTime)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = expiryTime;
    }

    public void UpdateDetails(string fullName, string email)
    {
        FullName = fullName;
        Email = email;
    }
}