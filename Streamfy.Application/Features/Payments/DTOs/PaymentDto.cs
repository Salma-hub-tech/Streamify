namespace Streamfy.Application.Features.Payments.DTOs;

public record PaymentHistoryDto(
    int Id,
    decimal Amount,
    string TransactionId,
    string Status,
    DateTime CreatedAt
);