using Streamfy.Domain.Common;
using Streamfy.Domain.Enums;

namespace Streamfy.Domain.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; private set; }

    // Internal IDs
    public int SubscriptionId { get; private set; }
    public Guid UserId { get; private set; }

    // Paymob IDs
    public string? PaymentIntentionId { get; private set; }

    public long? PaymobTransactionId { get; private set; }

    public long? PaymobOrderId { get; private set; }

    public PaymentStatus Status { get; private set; }

    // Navigation Properties
    public Subscription Subscription { get; private set; } = null!;
    public User User { get; private set; } = null!;

    private Payment()
    {
    }

    public Payment(
        decimal amount,
        int subscriptionId,
        Guid userId)
    {
        Amount = amount;
        SubscriptionId = subscriptionId;
        UserId = userId;

        Status = PaymentStatus.Pending;
    }

    public void SetPaymentIntention(string intentionId)
    {
        PaymentIntentionId = intentionId;
        UpdateTimestamp();
    }

    public void SetPaymobTransaction(long transactionId)
    {
        PaymobTransactionId = transactionId;
        UpdateTimestamp();
    }

    public void SetPaymobOrder(long orderId)
    {
        PaymobOrderId = orderId;
        UpdateTimestamp();
    }

    public void MarkAsSucceeded()
    {
        Status = PaymentStatus.Success;
        UpdateTimestamp();
    }

    public void MarkAsFailed()
    {
        Status = PaymentStatus.Failed;
        UpdateTimestamp();
    }
}