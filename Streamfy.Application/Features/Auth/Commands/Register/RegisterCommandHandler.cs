using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Common.Shared;
using Streamfy.Domain.Entities;
using Streamfy.Domain.Enums;
using System.Net;

namespace Streamfy.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, ResultGeneric<Guid>>
{
    private readonly UserManager<User> _userManager;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public RegisterCommandHandler(
        UserManager<User> userManager,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _emailService = emailService;
        _configuration = configuration;
    }

    public async Task<ResultGeneric<Guid>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        // Check if email already exists
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return ResultGeneric<Guid>.FailureResponse(
                "Email is already registered.");
        }

        // Create user
        var user = new User(
            request.FullName,
            request.Email,
            request.Email,
            UserRole.User);

        var identityResult = await _userManager.CreateAsync(user, request.Password);

        if (!identityResult.Succeeded)
        {
            return ResultGeneric<Guid>.FailureResponse(
                string.Join(", ", identityResult.Errors.Select(e => e.Description)));
        }

        // Generate email confirmation token
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        token = WebUtility.UrlEncode(token);

        // Read BaseUrl from appsettings.json
        var baseUrl = _configuration["AppSettings:BaseUrl"];

        var confirmationLink =
            $"{baseUrl}/api/Auth/confirm-email?email={user.Email}&token={token}";

        try
        {
            await _emailService.SendEmailAsync(
                user.Email!,
                "Confirm your Streamfy account",
                $"""
        <h2>Welcome to Streamfy 🎬</h2>

        <p>Thank you for registering.</p>

        <p>Please click the button below to verify your email.</p>

        <a href="{confirmationLink}">
            Verify Email
        </a>
        """);
        }
        catch (Exception ex)
        {
            return ResultGeneric<Guid>.FailureResponse(ex.Message);
        }

        return ResultGeneric<Guid>.SuccessResponse(
            user.Id,
            "Registration successful. Please check your email to verify your account.");
    }
}