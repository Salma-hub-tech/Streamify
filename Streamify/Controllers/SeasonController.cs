using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Seasons.Commands.CreateSeason;
using Streamfy.Application.Features.Seasons.Commands.DeleteSeason;
using Streamfy.Application.Features.Seasons.Commands.UpdateSeason;
using Streamfy.Application.Features.Seasons.Queries.GetAllSeasons;
using Streamfy.Application.Features.Seasons.Queries.GetSeasonById;
using Streamfy.Application.Features.Seasons.Queries.GetSeasonsByContentId;

namespace Streamfy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeasonController : ControllerBase
{
    private readonly IMediator _mediator;

    public SeasonController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateSeason(
        CreateSeasonCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(CreateSeason), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllSeasons(
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllSeasonsQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSeasonById(
    int id,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetSeasonByIdQuery(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("content/{contentId}")]
    public async Task<IActionResult> GetSeasonsByContentId(
    int contentId,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetSeasonsByContentIdQuery(contentId),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> UpdateSeason(
    int id,
    UpdateSeasonCommand command,
    CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();

        await _mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> DeleteSeason(
    int id,
    CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteSeasonCommand(id), cancellationToken);

        return NoContent();
    }
}