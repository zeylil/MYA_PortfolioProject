using System;
using System.Linq;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MyAcademy_PortfolioProject.Security;

public static class PortfolioAdminAuthentication
{
    public const string Scheme = "PortfolioAdminCookie";
    public const string Policy = "PortfolioAdmin";
    public const string SignInLimit = "PortfolioAdminSignIn";
    public const string Role = "Admin";

    public static IServiceCollection AddPortfolioAdmin(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AdminLoginOptions>(configuration.GetSection("PortfolioAdmin"));
        services.AddSingleton<IPasswordHasher<string>, PasswordHasher<string>>();

        services.AddAuthentication(Scheme).AddCookie(Scheme, options =>
        {
            options.LoginPath = "/AdminLogin/SignIn";
            options.AccessDeniedPath = "/AdminLogin/SignIn";
            options.Cookie.Name = "__Host-PortfolioAdmin";
            options.Cookie.Path = "/";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.ExpireTimeSpan = TimeSpan.FromHours(1);
            options.SlidingExpiration = false;
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policy, policy => policy
                .AddAuthenticationSchemes(Scheme)
                .RequireAuthenticatedUser()
                .RequireRole(Role));
        });

        services.Configure<MvcOptions>(options =>
            options.Conventions.Add(new AdminAreaAuthorizationConvention()));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(SignInLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
        });

        return services;
    }

    public static bool TryPrintPasswordHash(string[] args)
    {
        if (args.Length != 1 || args[0] != "--hash-admin-password")
            return false;

        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Bu komutu Visual Studio Terminali gibi etkileşimli bir terminalde çalıştır.");
            Environment.ExitCode = 1;
            return true;
        }

        Console.Write("Yönetici şifresi (en az 12 karakter, ekranda görünmez): ");
        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                    password.Length--;

                continue;
            }

            if (!char.IsControl(key.KeyChar) && password.Length < 128)
                password.Append(key.KeyChar);
        }
        Console.WriteLine();

        if (password.Length < 12 || string.IsNullOrWhiteSpace(password.ToString()))
        {
            Console.Error.WriteLine("Şifre 12–128 karakter olmalı.");
            Environment.ExitCode = 1;
            return true;
        }

        var hash = new PasswordHasher<string>().HashPassword("portfolio-admin", password.ToString());
        Console.WriteLine(hash);
        return true;
    }

    private sealed class AdminAreaAuthorizationConvention : IControllerModelConvention
    {
        public void Apply(ControllerModel controller)
        {
            var isAdminArea = controller.Attributes.OfType<AreaAttribute>().Any(area =>
                string.Equals(area.RouteValue, "Admin", StringComparison.OrdinalIgnoreCase));

            if (isAdminArea)
                controller.Filters.Add(new AuthorizeFilter(Policy));
        }
    }
}

public class AdminLoginOptions
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
