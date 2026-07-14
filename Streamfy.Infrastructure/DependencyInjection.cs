using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Authentication;
using Streamfy.Infrastructure.Models;
using Streamfy.Infrastructure.Payments;
using Streamfy.Infrastructure.Payments.Helpers;
using Streamfy.Infrastructure.Persistence;
using Streamfy.Infrastructure.Repositories;
using Streamfy.Infrastructure.Security;

namespace Streamfy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<AppDbContext>());

        services.AddIdentity<User, IdentityRole<Guid>>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;

            options.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // JWT
        services.AddScoped<IJwtProvider, JwtProvider>();

        // Repositories
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IContentRepository, ContentRepository>();
        services.AddScoped<IEpisodeRepository, EpisodeRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<
    IPaymentWebhookValidator,
    PaymentWebhookValidator>();

        // Paymob Settings
        services.Configure<PaymobSettings>(
            configuration.GetSection("Paymob"));

        // Paymob Gateway
        services.AddHttpClient<IPaymentGateway, PaymobGateway>();

        

        return services;
    }
}