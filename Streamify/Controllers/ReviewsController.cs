using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Reviews.Commands.CreateReview;
using Streamfy.Application.Features.Reviews.Commands.DeleteReview;
using Streamfy.Application.Features.Reviews.Commands.UpdateReview;
using Streamfy.Application.Features.Reviews.Queries.GetAverageRating;
using Streamfy.Application.Features.Reviews.Queries.GetMyReview;
using Streamfy.Application.Features.Reviews.Queries.GetReviewById;
using Streamfy.Application.Features.Reviews.Queries.GetReviewsByContent;
using Streamfy.Requests.Reviews;
using System.Security.Claims;

namespace Streamfy.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReview(
        CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var command = new CreateReviewCommand
        {
            UserId = userId,
            ContentId = request.ContentId,
            Rating = request.Rating,
            Comment = request.Comment
        };

        var id = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetReviewById), new { id }, new { id });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetReviewById(
    int id,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetReviewByIdQuery { Id = id },
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("content/{contentId}")]
    public async Task<IActionResult> GetReviewsByContent(
    int contentId,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetReviewsByContentQuery
            {
                ContentId = contentId
            },
            cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpGet("content/{contentId}/my-review")]
    public async Task<IActionResult> GetMyReview(
    int contentId,
    CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _mediator.Send(new GetMyReviewQuery
        {
            UserId = userId,
            ContentId = contentId
        }, cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("content/{contentId}/average-rating")]
    public async Task<IActionResult> GetAverageRating(
    int contentId,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAverageRatingQuery
            {
                ContentId = contentId
            },
            cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReview(
    int id,
    UpdateReviewRequest request,
    CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _mediator.Send(new UpdateReviewCommand
        {
            Id = id,
            UserId = userId,
            Rating = request.Rating,
            Comment = request.Comment
        }, cancellationToken);

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(
    int id,
    CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _mediator.Send(new DeleteReviewCommand
        {
            Id = id,
            UserId = userId
        }, cancellationToken);

        return NoContent();
    }
}