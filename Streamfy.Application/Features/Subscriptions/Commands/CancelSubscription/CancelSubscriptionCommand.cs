using MediatR;

namespace Streamfy.Application.Features.Subscriptions.Commands.CancelSubscription;

public sealed record CancelSubscriptionCommand(int SubscriptionId) : IRequest<bool>;