using MediatR;
using Streamfy.Application.Features.Subscriptions.DTOs;

namespace Streamfy.Application.Features.Subscriptions.Queries.GetSubscriptions;

public sealed record GetSubscriptionsQuery : IRequest<List<SubscriptionDto>>;