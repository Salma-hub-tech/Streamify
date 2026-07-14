using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Users.Commands.DeleteUser;
using Streamfy.Application.Features.Users.Commands.UpdateUser;
using Streamfy.Application.Features.Users.Queries.GetUserId;
using Streamfy.Application.Features.Users.Queries.GetUserProfile;
using System.Security.Claims;

namespace Streamfy.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
        {
            return Unauthorized(new { Message = "Invalid user token." });
        }

        var result = await _mediator.Send(new GetUserProfileQuery(userId), cancellationToken);

        if (result is null)
            return NotFound(new { Message = "User profile not found." });

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);

        if (user is null)
            return NotFound(new { Message = $"User with ID {id} not found." });

        return Ok(user);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateUserCommand(id, dto.FullName, dto.Email), cancellationToken);

        if (!result)
            return NotFound(new { Message = $"User with ID {id} not found." });

        return Ok(new { Message = "User updated successfully." });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id), cancellationToken);

        if (!result)
            return NotFound(new { Message = $"User with ID {id} not found." });

        return Ok(new { Message = "User deleted successfully." });
    }
}

public sealed record UpdateUserDto(string FullName, string Email);