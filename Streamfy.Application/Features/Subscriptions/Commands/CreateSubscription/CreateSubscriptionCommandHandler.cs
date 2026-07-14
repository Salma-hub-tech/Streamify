using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;
using Streamfy.Domain.Enums;
using System.Security.Claims;

namespace Streamfy.Application.Features.Subscriptions.Commands.CreateSubscription;

public sealed class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CreateSubscriptionCommandHandler(IApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public async Task<int> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {

        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
            throw new Exception("User is not authenticated!");

        Guid currentUserId = Guid.Parse(userIdClaim);

        var plan = await _context.Plans
            .FirstOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken);

        if (plan == null)
            throw new Exception("Plan not found!");

        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(plan.DurationInDays);

        var subscription = new Subscription(
            currentUserId,
            plan.Id,
            startDate,
            endDate,
            SubscriptionStatus.Active
        );

        //var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //if (string.IsNullOrEmpty(userIdClaim))
        //    throw new Exception("User is not authenticated!");

        //int currentUserId = int.Parse(userIdClaim);

        //var plan = await _context.Plans
        //    .FirstOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken);

        //if (plan == null)
        //    throw new Exception("Plan not found!");

        //var startDate = DateTime.UtcNow;
        //var endDate = startDate.AddDays(plan.DurationInDays);


        //var subscription = new Subscription
        //{
        //    UserId = currentUserId,
        //    PlanId = plan.Id,
        //    StartDate = startDate,
        //    EndDate = endDate,
        //    SubscriptionStatus = SubscriptionStatus.Active
        //};


        await _context.Subscriptions.AddAsync(subscription, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return subscription.Id;
    }
}