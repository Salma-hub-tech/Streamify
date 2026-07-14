using MediatR;
using Streamfy.Application.Features.Payments.DTOs;

namespace Streamfy.Application.Features.Payments.Commands.ProcessPayment;

public sealed record CreatePaymentCommand(
    int SubscriptionId,
    Guid UserId
) : IRequest<CreatePaymentResponseDto>;