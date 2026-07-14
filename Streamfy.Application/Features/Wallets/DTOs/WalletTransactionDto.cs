using Streamfy.Domain.Enums;

namespace Streamfy.Application.Features.Wallets.DTOs;

public class WalletTransactionDto
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public string TransactionId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public int SubscriptionId { get; set; }

    public Guid UserId { get; set; }
}