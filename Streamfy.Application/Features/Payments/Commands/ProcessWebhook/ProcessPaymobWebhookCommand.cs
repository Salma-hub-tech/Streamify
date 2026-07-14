using MediatR;
using Streamfy.Application.Features.Payments.Webhook.Models;

namespace Streamfy.Application.Features.Payments.Commands.ProcessWebhook;

public sealed record ProcessPaymobWebhookCommand(
    PaymentWebhookRequest Request)
    : IRequest<Unit>;