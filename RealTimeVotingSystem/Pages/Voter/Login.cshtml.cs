using System.ComponentModel.DataAnnotations;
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
    [Required(ErrorMessage = "Enter your full name or email.")]
    [Display(Name = "Full name or email")]
    public string FullNameOrEmail { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        string passwordHash;
        using (var sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(Password);
            var hash = sha.ComputeHash(bytes);
            passwordHash = Convert.ToBase64String(hash);
        }

        var input = FullNameOrEmail.Trim();
        var isEmail = input.Contains('@');

        var voter = isEmail
            ? await _context.Voters.FirstOrDefaultAsync(v => v.Email != null && v.Email == input && v.PasswordHash == passwordHash)
            : await _context.Voters.FirstOrDefaultAsync(v => v.FullName == input && v.PasswordHash == passwordHash);

        if (voter == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid name/email or password. Check your details or sign up first.");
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

