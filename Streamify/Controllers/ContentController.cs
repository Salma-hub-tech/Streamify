using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Content.Commands.CreateContent;
using Streamfy.Application.Features.Content.Commands.DeleteContent;
using Streamfy.Application.Features.Content.Commands.UpdateContent;
using Streamfy.Application.Features.Content.Queries.GetAllContent;
using Streamfy.Application.Features.Content.Queries.GetContentById;
using Streamfy.Application.Features.Content.Queries.SearchContent;

namespace Streamfy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ContentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateContent(
        CreateContentCommand command,
        CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(GetContentById),
                new { id },
                new { id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContentById(
    int id,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetContentByIdQuery(id),
                cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllContents(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllContentQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateContent(
    int id,
    UpdateContentCommand command,
    CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest();

            var result = await _mediator.Send(command, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteContent(
    int id,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new DeleteContentCommand(id),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
    [FromQuery] SearchContentQuery query,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }
    }
}
