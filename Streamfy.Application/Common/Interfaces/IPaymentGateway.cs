using Streamfy.Application.Common.Models;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface IPaymentGateway
{
    Task<PaymentResult> CreatePaymentAsync(
        User user,
        decimal amount,
        string currency);

    Task<bool> VerifyPaymentAsync(string transactionId);
}