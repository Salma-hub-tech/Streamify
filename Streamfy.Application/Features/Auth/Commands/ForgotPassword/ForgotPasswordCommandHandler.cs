using MediatR;
using Microsoft.AspNetCore.Identity;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Common.Shared;
using Streamfy.Domain.Entities;
using System.Net;

namespace Streamfy.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler
    : IRequestHandler<ForgotPasswordCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly IEmailService _emailService;

    public ForgotPasswordCommandHandler(
        UserManager<User> userManager,
        IEmailService emailService)
    {
        _userManager = userManager;
        _emailService = emailService;
    }

    public async Task<Result> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        // Security Best Practice
        if (user == null)
        {
            return Result.SuccessResponse(
                "If the email exists, a password reset link has been sent.");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        token = WebUtility.UrlEncode(token);

        var resetLink =
            $"https://localhost:7101/api/Auth/reset-password?email={user.Email}&token={token}";

        await _emailService.SendEmailAsync(
            user.Email!,
            "Reset your Streamfy password",
            $"""
            <h2>Reset Password</h2>

            <p>Click the button below to reset your password.</p>

            <a href="{resetLink}">
                Reset Password
            </a>

            <p>If you didn't request this, ignore this email.</p>
            """);

        return Result.SuccessResponse(
            "If the email exists, a password reset link has been sent.");
    }
}