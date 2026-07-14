using MediatR;

namespace Streamfy.Application.Features.Subscriptions.Commands.CreateSubscription;

public sealed record CreateSubscriptionCommand(int PlanId) : IRequest<int>;