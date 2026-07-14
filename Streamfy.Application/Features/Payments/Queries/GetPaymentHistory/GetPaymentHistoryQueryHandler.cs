using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Payments.DTOs;

namespace Streamfy.Application.Features.Payments.Queries.GetPaymentHistory;

public sealed class GetPaymentHistoryQueryHandler
    : IRequestHandler<GetPaymentHistoryQuery, IReadOnlyList<PaymentHistoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPaymentHistoryQueryHandler(
        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PaymentHistoryDto>> Handle(
        GetPaymentHistoryQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(p => p.UserId == request.UserId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PaymentHistoryDto
            {
                Id = p.Id,
                Amount = p.Amount,
                PaymentIntentionId = p.PaymentIntentionId,
                PaymobTransactionId = p.PaymobTransactionId,
                PaymobOrderId = p.PaymobOrderId,
                SubscriptionId = p.SubscriptionId,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}