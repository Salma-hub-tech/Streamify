using Streamfy.Application.Features.Payments.Webhook.Models;
using Streamfy.Infrastructure.Payments.Models;

namespace Streamfy.Application.Common.Interfaces;

public interface IPaymentWebhookValidator
{
    bool IsValid(PaymentWebhookRequest request);
}