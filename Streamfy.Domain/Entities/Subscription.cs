using Streamfy.Domain.Enums;

namespace Streamfy.Domain.Entities;

public class Subscription
{
    private Subscription() { }
    public int Id { get; private set; }

    public Guid UserId { get; private set; }
    public int PlanId { get; private set; }

    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public SubscriptionStatus SubscriptionStatus { get; private set; }

    // Navigation Properties
    public User User { get; private set; } = null!;
    public Plan Plan { get; private set; } = null!;

    public Subscription(Guid userId, int planId, DateTime startDate, DateTime endDate, SubscriptionStatus status)
    {
        UserId = userId;
        PlanId = planId;
        StartDate = startDate;
        EndDate = endDate;
        SubscriptionStatus = status;
    }

    public void UpdateStatus(SubscriptionStatus newStatus)
    {
        SubscriptionStatus = newStatus;
    }
}