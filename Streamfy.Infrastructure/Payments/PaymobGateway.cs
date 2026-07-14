using Microsoft.Extensions.Options;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Common.Models;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Models;
using Streamfy.Infrastructure.Payments.Helpers;
using Streamfy.Infrastructure.Payments.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Streamfy.Infrastructure.Payments;

public class PaymobGateway : IPaymentGateway
{
    private readonly HttpClient _httpClient;
    private readonly PaymobSettings _settings;

    public PaymobGateway(
        HttpClient httpClient,
        IOptions<PaymobSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public async Task<PaymentResult> CreatePaymentAsync(
        User user,
        decimal amount,
        string currency)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Token",
                    _settings.SecretKey);

            var (firstName, lastName) =
                UserNameHelper.Split(user.FullName);

            var request = new PaymobIntentionRequest
            {
                Amount = (int)(amount * 100),

                Currency = currency,

                PaymentMethods =
                [
                    _settings.IntegrationId
                ],

                Items =
                [
                    new ItemRequest
                    {
                        Name = "Streamfy Subscription",
                        Amount = (int)(amount * 100),
                        Quantity = 1
                    }
                ],

                BillingData = new BillingDataRequest
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = user.Email!,
                    PhoneNumber =
                        string.IsNullOrWhiteSpace(user.PhoneNumber)
                            ? "01000000000"
                            : user.PhoneNumber
                }
            };

            var json = JsonSerializer.Serialize(request);

            var response =
                await _httpClient.PostAsync(
                    $"{_settings.BaseUrl}/v1/intention/",
                    new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = await response.Content.ReadAsStringAsync()
                };
            }

            var content = await response.Content.ReadAsStringAsync();
            //throw new Exception(content);
            //Console.WriteLine(content);

            var result =
                JsonSerializer.Deserialize<PaymobIntentionResponse>(
                    content,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (result == null)
            {
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = "Invalid response received from Paymob."
                };
            }

            var paymentKey = result.PaymentKeys.FirstOrDefault();

            if (paymentKey == null)
            {
                throw new Exception("Paymob returned no payment key.");
            }

            return new PaymentResult
            {
                IsSuccess = true,
                TransactionId = result.Id,
                IntentionOrderId = result.IntentionOrderId,
                PaymentUrl =
    $"{_settings.BaseUrl}/unifiedcheckout/?publicKey={_settings.PublicKey}&clientSecret={result.ClientSecret}"
            };
        }
        //catch (Exception ex)
        //{
        //    return new PaymentResult
        //    {
        //        IsSuccess = false,
        //        Message = ex.Message
        //    };
        //}
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<bool> VerifyPaymentAsync(string transactionId)
    {
        await Task.CompletedTask;

        return true;
    }
}