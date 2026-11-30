using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MyAcademy_PortfolioProject.Models;
using MyAcademy_PortfolioProject.Security;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;

namespace MyAcademy_PortfolioProject.Controllers
{

    [Route("AdminLogin")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AdminLoginController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IPasswordHasher<string> _hasher;

        public AdminLoginController(
      PortfolioContext context,
      IPasswordHasher<string> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        [AllowAnonymous]
        [HttpGet("SignIn")]
        public IActionResult SignIn(string? returnUrl = null)
        {
            if (User.IsInRole(PortfolioAdminAuthentication.Role))
                return GoToAdmin(returnUrl);

            return View(new AdminSignInInput { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost("SignIn")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(PortfolioAdminAuthentication.SignInLimit)]
        public async Task<IActionResult> SignIn(AdminSignInInput input)
        {
            if (!ModelState.IsValid)
                return View(input);

            var normalizedEmail = input.Email.Trim().ToLowerInvariant();

            var admin = await _context.AdminUsers
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Email == normalizedEmail);

            if (admin is null || !VerifyPassword(admin.PasswordHash, input.Password))
            {
                ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
                return View(input);
            }

            var email = admin.Email;
            var identity = new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Role, PortfolioAdminAuthentication.Role)
        }, PortfolioAdminAuthentication.Scheme);

            await HttpContext.SignInAsync(
                PortfolioAdminAuthentication.Scheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false });

            return GoToAdmin(input.ReturnUrl);
        }

        [Authorize(Policy = PortfolioAdminAuthentication.Policy)]
        [HttpPost("Logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(PortfolioAdminAuthentication.Scheme);
            return RedirectToAction("Index", "Default", new { area = "" });
        }

        private bool VerifyPassword(string hash, string password)
        {
            try
            {
                return _hasher.VerifyHashedPassword("portfolio-admin", hash, password)
                    != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private IActionResult GoToAdmin(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl!);

            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }
    }
}