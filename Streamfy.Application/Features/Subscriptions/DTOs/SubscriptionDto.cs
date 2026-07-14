namespace Streamfy.Application.Features.Subscriptions.DTOs;

public record SubscriptionDto(
    int Id,
    string UserName,
    string PlanName,
    DateTime StartDate,
    DateTime EndDate,
    string Status
);