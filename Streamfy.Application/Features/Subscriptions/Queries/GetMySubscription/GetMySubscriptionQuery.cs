using MediatR;
using Streamfy.Application.Features.Subscriptions.DTOs; 

namespace Streamfy.Application.Features.Subscriptions.Queries.GetMySubscription;

public sealed record GetMySubscriptionQuery : IRequest<SubscriptionDto>;