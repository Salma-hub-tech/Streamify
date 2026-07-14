using MediatR;
using Microsoft.AspNetCore.Identity;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Common.Shared;
using Streamfy.Domain.Entities;
using System.Net;

namespace Streamfy.Application.Features.Auth.Commands.SendEmailVerification;


public class SendEmailVerificationCommandHandler
    : IRequestHandler<SendEmailVerificationCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly IEmailService _emailService;

    public SendEmailVerificationCommandHandler(
        UserManager<User> userManager,
        IEmailService emailService)
    {
        _userManager = userManager;
        _emailService = emailService;
    }

    public async Task<Result> Handle(
        SendEmailVerificationCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            return Result.FailureResponse("User not found.");

        if (user.EmailConfirmed)
            return Result.FailureResponse("Email is already confirmed.");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        token = WebUtility.UrlEncode(token);

        var confirmationLink =
            $"https://localhost:7101/api/Auth/confirm-email?email={user.Email}&token={token}";

        await _emailService.SendEmailAsync(
            user.Email!,
            "Confirm your email",
            $"""
            <h2>Welcome to Streamfy</h2>

            <p>Please click the link below to verify your email.</p>

            <a href="{confirmationLink}">
                Verify Email
            </a>
            """);

        return Result.SuccessResponse(
            "Verification email sent successfully.");
    }
}