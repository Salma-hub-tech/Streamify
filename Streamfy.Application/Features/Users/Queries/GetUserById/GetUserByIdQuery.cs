using MediatR;
using Streamfy.Application.Features.Users.Queries.GetUserProfile;

namespace Streamfy.Application.Features.Users.Queries.GetUserId;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserProfileDto?>
{
    public GetUserByIdQuery(int id) : this(new Guid(id, 0, 0, new byte[8]))
    {
    }
}
