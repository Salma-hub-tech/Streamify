using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Subscriptions.DTOs;
using Streamfy.Domain.Enums;
using System.Security.Claims;

public sealed record GetMySubscriptionQuery : IRequest<SubscriptionDto>;

public sealed class GetMySubscriptionQueryHandler : IRequestHandler<GetMySubscriptionQuery, SubscriptionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetMySubscriptionQueryHandler(IApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SubscriptionDto> Handle(GetMySubscriptionQuery request, CancellationToken cancellationToken)
    {
        var userIdString = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated or ID is invalid.");
        }

        return await _context.Subscriptions
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.SubscriptionStatus == SubscriptionStatus.Active)
            .Select(s => new SubscriptionDto(
                s.Id,
                s.User.FullName,
                s.Plan.Name,
                s.StartDate,
                s.EndDate,
                s.SubscriptionStatus.ToString()
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}