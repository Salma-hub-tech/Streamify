using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Auth.Commands.ConfirmEmail;
using Streamfy.Application.Features.Auth.Commands.Logout;
using Streamfy.Application.Features.Auth.Commands.RefreshToken;
using Streamfy.Application.Features.Auth.Commands.Register;
using Streamfy.Application.Features.Auth.Commands.ResetPassword;
using Streamfy.Application.Features.Auth.Commands.SendEmailVerification;
using Streamfy.Application.Features.Auth.Queries.Login;
using Streamfy.Domain.Enums;

namespace Streamfy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);

            if (!result.IsSuccess)
                return Unauthorized(new { Message = result.Message });

            SetRefreshTokenCookie(result.Data!.RefreshToken, result.Data.ExpiresAt);

            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken) 
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                return BadRequest(new { Message = "Session has expired." });

            var result = await _mediator.Send(new RefreshTokenCommand(refreshToken), cancellationToken);

            if (!result.IsSuccess) 
                return Unauthorized(result);

            SetRefreshTokenCookie(result.Data.RefreshToken, result.Data.ExpiresAt);

            return Ok(result);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken) 
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                return BadRequest(new { Message = "Refresh token is missing." });

            var result = await _mediator.Send(new LogoutCommand(refreshToken), cancellationToken);

            if (!result) 
                return BadRequest(new { Message = "Invalid or already expired refresh token." });

            Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });

            return Ok(new { Message = "Logged out successfully!" });
        }

        private void SetRefreshTokenCookie(string refreshToken, DateTime expiresAt)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expiresAt
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }

        [HttpPost("send-email-verification")]
        public async Task<IActionResult> SendEmailVerification(
    SendEmailVerificationCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(
    [FromQuery] string email,
    [FromQuery] string token)
        {
            await _mediator.Send(
        new ConfirmEmailCommand(email, token));

            
            return Ok();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
    ForgotPasswordCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
    [FromBody] ResetPasswordCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        
    }
}
