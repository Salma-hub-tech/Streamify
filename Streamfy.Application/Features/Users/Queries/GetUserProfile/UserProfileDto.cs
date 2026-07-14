namespace Streamfy.Application.Features.Users.Queries.GetUserProfile;

public sealed record UserProfileDto(
    Guid Id,
    string FullName,
    string Email,
    string? AvatarUrl 
);