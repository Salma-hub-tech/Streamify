using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Episodes.Commands.CreateEpisode;
using Streamfy.Application.Features.Episodes.Commands.DeleteEpisode;
using Streamfy.Application.Features.Episodes.Commands.UpdateEpisode;
using Streamfy.Application.Features.Episodes.Queries.GetAllEpisodes;
using Streamfy.Application.Features.Episodes.Queries.GetEpisodeById;
using Streamfy.Application.Features.Episodes.Queries.GetEpisodesBySeasonId;

namespace Streamfy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EpisodeController : ControllerBase
{
    private readonly IMediator _mediator;

    public EpisodeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateEpisode(
        CreateEpisodeCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetEpisodeById),
            new { id },
            new { id });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEpisodeById(
    int id,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEpisodeByIdQuery(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEpisodes(
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllEpisodesQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("season/{seasonId}")]
    public async Task<IActionResult> GetEpisodesBySeasonId(
    int seasonId,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEpisodesBySeasonIdQuery(seasonId),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> UpdateEpisode(
    int id,
    UpdateEpisodeCommand command,
    CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();

        await _mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> DeleteEpisode(
    int id,
    CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteEpisodeCommand(id), cancellationToken);

        return NoContent();
    }
}