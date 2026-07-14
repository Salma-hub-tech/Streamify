using System.Security.Cryptography;
using System.Text;
using Streamfy.Application.Features.Payments.Webhook.Models;

namespace Streamfy.Infrastructure.Payments.Helpers;

public static class HmacValidator
{
    public static bool IsValid(
        PaymentWebhookRequest request,
        string hmacSecret)
    {
        var obj = request.Obj;

        var concatenated =
            $"{obj.AmountCents}" +
            $"{obj.CreatedAt}" +
            $"{obj.Currency}" +
            $"{obj.ErrorOccured.ToString().ToLower()}" +
            $"{obj.HasParentTransaction.ToString().ToLower()}" +
            $"{obj.Id}" +
            $"{obj.IntegrationId}" +
            $"{obj.Is3dSecure.ToString().ToLower()}" +
            $"{obj.IsAuth.ToString().ToLower()}" +
            $"{obj.IsCapture.ToString().ToLower()}" +
            $"{obj.IsRefunded.ToString().ToLower()}" +
            $"{obj.IsStandalonePayment.ToString().ToLower()}" +
            $"{obj.IsVoided.ToString().ToLower()}" +
            $"{obj.Order.Id}" +
            $"{obj.Owner}" +
            $"{obj.Pending.ToString().ToLower()}" +
            $"{obj.Success.ToString().ToLower()}";

        using var hmac =
            new HMACSHA512(Encoding.UTF8.GetBytes(hmacSecret));

        var hashBytes =
            hmac.ComputeHash(Encoding.UTF8.GetBytes(concatenated));

        var generatedHmac =
            BitConverter.ToString(hashBytes)
                .Replace("-", "")
                .ToLowerInvariant();

        return generatedHmac == request.Hmac.ToLowerInvariant();
    }
}