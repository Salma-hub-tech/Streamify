using MediatR;

namespace Streamfy.Application.Features.Users.Queries.GetUserProfile;

public sealed record GetUserProfileQuery(Guid UserId) : IRequest<UserProfileDto?>;