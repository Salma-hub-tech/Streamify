using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Payments.DTOs;
using Streamfy.Domain.Entities;
using Streamfy.Domain.Enums;

namespace Streamfy.Application.Features.Payments.Commands.ProcessPayment;

public sealed class CreatePaymentCommandHandler
    : IRequestHandler<CreatePaymentCommand, CreatePaymentResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;

    public CreatePaymentCommandHandler(
        IApplicationDbContext context,
        IPaymentGateway paymentGateway)
    {
        _context = context;
        _paymentGateway = paymentGateway;
    }

    public async Task<CreatePaymentResponseDto> Handle(
        CreatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var subscription = await _context.Subscriptions
            .Include(s => s.Plan)
            .FirstOrDefaultAsync(
                s => s.Id == request.SubscriptionId &&
                     s.UserId == request.UserId,
                cancellationToken);

        if (subscription is null)
            throw new Exception("Subscription not found.");

        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Id == request.UserId,
                cancellationToken);

        if (user is null)
            throw new Exception("User not found.");

        var paymentResult = await _paymentGateway.CreatePaymentAsync(
            user,
            subscription.Plan.Price,
            "EGP");

        if (!paymentResult.IsSuccess)
            throw new Exception(paymentResult.Message);

        var payment = new Payment(
    subscription.Plan.Price,
    subscription.Id,
    user.Id);

        payment.SetPaymentIntention(paymentResult.TransactionId!);

        payment.SetPaymobOrder(paymentResult.IntentionOrderId);

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync(cancellationToken);

        return new CreatePaymentResponseDto(
            paymentResult.PaymentUrl!,
            paymentResult.TransactionId!);
    }
}