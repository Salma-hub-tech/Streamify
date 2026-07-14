using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Users.Queries.GetUserId;
using Streamfy.Application.Features.Users.Queries.GetUserProfile;
using System.Linq;

namespace Streamfy.Application.Features.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserProfileDto?>
{
    private readonly IApplicationDbContext _context;

    public GetUserByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Users
    .AsNoTracking()
    .Where(u => u.Id == request.Id)
    .Select(u => new UserProfileDto(
        u.Id, 
        u.FullName,
        u.Email,
        u.ProfileImageUrl
    ))
    .FirstOrDefaultAsync(cancellationToken);
    }
}