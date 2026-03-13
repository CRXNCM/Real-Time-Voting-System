using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Data;
using RealTimeVotingSystem.Models;
using System.Security.Cryptography;
using System.Text;

namespace RealTimeVotingSystem.Pages;

public class RegisterModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public RegisterModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    public string? StudentId { get; set; }

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName))
        {
            ModelState.AddModelError(nameof(FullName), "Name is required.");
            return Page();
        }
        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
        {
            ModelState.AddModelError(nameof(Password), "Password must be at least 4 characters.");
            return Page();
        }

        string passwordHash;
        using (var sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(Password);
            var hash = sha.ComputeHash(bytes);
            passwordHash = Convert.ToBase64String(hash);
        }

        var voter = new RealTimeVotingSystem.Models.Voter
        {
            FullName = FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
            StudentId = string.IsNullOrWhiteSpace(StudentId) ? null : StudentId.Trim(),
            PasswordHash = passwordHash,
            RegisteredAt = DateTime.UtcNow
        };

        _context.Voters.Add(voter);
        await _context.SaveChangesAsync();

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

