using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Data;
using System.Security.Cryptography;
using System.Text;

namespace RealTimeVotingSystem.Pages;

public class LoginModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public LoginModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Password))
        {
            ModelState.AddModelError(string.Empty, "Full name and password are required.");
            return Page();
        }

        string passwordHash;
        using (var sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(Password);
            var hash = sha.ComputeHash(bytes);
            passwordHash = Convert.ToBase64String(hash);
        }

        var voter = await _context.Voters
            .FirstOrDefaultAsync(v => v.FullName == FullName.Trim() && v.PasswordHash == passwordHash);

        if (voter == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid credentials.");
            return Page();
        }

        Response.Cookies.Append("VoterId", voter.Id.ToString(), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });

        Response.Cookies.Append("VoterName", voter.FullName, new CookieOptions
        {
            HttpOnly = false,
            IsEssential = true,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });

        return RedirectToPage("/Index");
    }
}

