using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Subscriptions.Commands.CancelSubscription;
using Streamfy.Application.Features.Subscriptions.Commands.CreateSubscription;
using Streamfy.Application.Features.Subscriptions.Queries.GetSubscriptions;

namespace Streamfy.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class SubscriptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubscriptionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] CreateSubscriptionCommand command)
    {
        var subId = await _mediator.Send(command);
        return Ok(new { Message = "Subscribed successfully!", SubscriptionId = subId });
    }

    [HttpGet]
    [Authorize(Roles = "Admin")] 
    public async Task<IActionResult> GetSubscriptions()
    {
        var subscriptions = await _mediator.Send(new GetSubscriptionsQuery());
        return Ok(subscriptions);
    }

    [HttpGet("my-subscription")]
    public async Task<IActionResult> GetMySubscription() => Ok(await _mediator.Send(new GetMySubscriptionQuery()));

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _mediator.Send(new CancelSubscriptionCommand(id));
        return result ? Ok("Subscription cancelled.") : NotFound();
    }
}