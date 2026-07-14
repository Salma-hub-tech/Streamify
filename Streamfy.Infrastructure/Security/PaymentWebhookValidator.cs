using Microsoft.Extensions.Configuration;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Payments.Webhook.Models;
using Streamfy.Infrastructure.Payments.Helpers;

namespace Streamfy.Infrastructure.Security;

public class PaymentWebhookValidator : IPaymentWebhookValidator
{
    private readonly IConfiguration _configuration;

    public PaymentWebhookValidator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool IsValid(PaymentWebhookRequest request)
    {
        var hmacSecret = _configuration["Paymob:HmacSecret"]!;

        return HmacValidator.IsValid(request, hmacSecret);
    }
}