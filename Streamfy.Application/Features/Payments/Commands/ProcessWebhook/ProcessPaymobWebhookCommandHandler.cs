using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Enums;

namespace Streamfy.Application.Features.Payments.Commands.ProcessWebhook;

public sealed class ProcessPaymobWebhookCommandHandler
    : IRequestHandler<ProcessPaymobWebhookCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentWebhookValidator _validator;

    public ProcessPaymobWebhookCommandHandler(
        IApplicationDbContext context,
        IPaymentWebhookValidator validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Unit> Handle(
        ProcessPaymobWebhookCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;

        // ===== TEMP DEBUG =====
        Console.WriteLine("======================================");
        Console.WriteLine("Webhook Received From Paymob");
        Console.WriteLine(JsonSerializer.Serialize(request));
        Console.WriteLine("======================================");
        // ======================

        // Validate HMAC
        if (!_validator.IsValid(request))
            throw new UnauthorizedAccessException("Invalid Paymob HMAC.");

        // Find Payment using Paymob Order Id
        var payment = await _context.Payments
            .Include(p => p.Subscription)
            .FirstOrDefaultAsync(
                p => p.PaymobOrderId == request.Obj.Order.Id,
                cancellationToken);

        if (payment is null)
        {
            Console.WriteLine($"Payment not found. OrderId = {request.Obj.Order.Id}");
            return Unit.Value;
        }

        // Ignore duplicated webhook calls
        if (payment.Status == PaymentStatus.Success)
        {
            Console.WriteLine("Payment already processed.");
            return Unit.Value;
        }

        if (request.Obj.Success)
        {
            payment.SetPaymobTransaction(request.Obj.Id);

            payment.MarkAsSucceeded();

            payment.Subscription.UpdateStatus(
                SubscriptionStatus.Active);

            Console.WriteLine("Payment marked as SUCCESS.");
        }
        else
        {
            payment.MarkAsFailed();

            Console.WriteLine("Payment marked as FAILED.");
        }

        await _context.SaveChangesAsync(cancellationToken);

        Console.WriteLine("Database updated successfully.");

        return Unit.Value;
    }
}