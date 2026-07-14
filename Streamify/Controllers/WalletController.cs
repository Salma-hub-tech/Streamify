using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Wallets.Queries.GetAdminEarningsSummary;
using Streamfy.Application.Features.Wallets.Queries.GetAdminTransactions;
using Streamfy.Application.Features.Wallets.Queries.GetAdminWallet;
using Streamfy.Application.Features.Wallets.Queries.GetPlatformRevenue;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] 
public class WalletController : ControllerBase
{
    private readonly IMediator _mediator;

    public WalletController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("my-wallet")]
    public async Task<IActionResult> GetAdminWallet(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAdminWalletQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetAdminTransactions(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAdminTransactionsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("earnings-summary")]
    public async Task<IActionResult> GetEarningsSummary(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAdminEarningsSummaryQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("platform-revenue")]
    public async Task<IActionResult> GetPlatformRevenue(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPlatformRevenueQuery(), cancellationToken);
        return Ok(result);
    }
}