using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces; 

namespace Streamfy.Application.Features.Users.Queries.GetUserProfile;

public sealed class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileDto?>
{
    private readonly IApplicationDbContext _context;

    public GetUserProfileQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileDto?> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking() 
            .Where(u => u.Id == request.UserId)
            .Select(u => new UserProfileDto(
                u.Id,
                u.FullName,
                u.Email,
                u.ProfileImageUrl
            ))
            .FirstOrDefaultAsync(cancellationToken);

        return user;
    }
}