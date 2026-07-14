using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.API.Extensions;
using Streamfy.Application.Features.Payments.Commands.ProcessPayment;
using Streamfy.Application.Features.Payments.Commands.ProcessWebhook;
using Streamfy.Application.Features.Payments.Queries.GetPaymentHistory;
using Streamfy.Application.Features.Payments.Webhook.Models;
using Streamfy.Requests.Payments;

namespace Streamfy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePayment(
        CreatePaymentRequest request)
    {
        var command = new CreatePaymentCommand(
            request.SubscriptionId,
            User.GetUserId());

        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook(
        [FromBody] PaymentWebhookRequest request)
    {
        await _mediator.Send(
            new ProcessPaymobWebhookCommand(request));

        return Ok();
    }

    [Authorize]
    [HttpGet("history")]
    public async Task<ActionResult<IReadOnlyList<PaymentHistoryDto>>> GetHistory()
    {
        var result = await _mediator.Send(
            new GetPaymentHistoryQuery(User.GetUserId()));

        return Ok(result);
    }
}