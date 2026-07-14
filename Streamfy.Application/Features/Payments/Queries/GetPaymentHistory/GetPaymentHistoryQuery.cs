using MediatR;
using Streamfy.Application.Features.Payments.DTOs;

namespace Streamfy.Application.Features.Payments.Queries.GetPaymentHistory;

public record GetPaymentHistoryQuery(Guid UserId)
    : IRequest<IReadOnlyList<PaymentHistoryDto>>;