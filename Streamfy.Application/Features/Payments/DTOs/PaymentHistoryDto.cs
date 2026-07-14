public sealed class PaymentHistoryDto
{
    public int Id { get; init; }

    public decimal Amount { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public string? PaymentIntentionId { get; init; }

    public long? PaymobTransactionId { get; init; }

    public long? PaymobOrderId { get; init; }

    public int SubscriptionId { get; init; }
}