using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Data;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages;

[AllowAnonymous]
public class AdminLoginModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly AdminAuditService _auditService;

    public AdminLoginModel(ApplicationDbContext dbContext, AdminAuditService auditService)
    {
        _dbContext = dbContext;
        _auditService = auditService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var adminUser = await _dbContext.AdminUsers
            .FirstOrDefaultAsync(a => a.Username == Input.Username);

        if (adminUser != null && adminUser.PasswordHash == SimplePasswordHasher.Hash(Input.Password))
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, Input.Username),
                new(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false
                });

            await _auditService.LogAsync(Input.Username, AdminAuditService.ActionLogin);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToPage("/Admin");
        }

        ErrorMessage = "Invalid administrator credentials.";
        return Page();
    }
}

