using Streamfy.Infrastructure.Payments.Models;

namespace Streamfy.Application.Features.Payments.Webhook.Models;

public class PaymentWebhookRequest
{
    public PaymentWebhookObject Obj { get; set; } = default!;

    public string Hmac { get; set; } = string.Empty;
}