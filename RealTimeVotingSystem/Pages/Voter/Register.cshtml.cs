using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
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
    [Required(ErrorMessage = "Full name is required.")]
    [Display(Name = "Full name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email")]
    [StringLength(200)]
    public string? Email { get; set; }

    [BindProperty]
    [Display(Name = "Student ID")]
    [StringLength(50)]
    public string? StudentId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Password is required.")]
    [MinLength(4, ErrorMessage = "Password must be at least 4 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Please confirm your password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var nameExists = await _context.Voters.AnyAsync(v => v.FullName == FullName.Trim());
        if (nameExists)
        {
            ModelState.AddModelError(nameof(FullName), "A voter with this name is already registered. Try logging in.");
            return Page();
        }

        if (!string.IsNullOrWhiteSpace(Email))
        {
            var emailExists = await _context.Voters.AnyAsync(v => v.Email != null && v.Email == Email.Trim());
            if (emailExists)
            {
                ModelState.AddModelError(nameof(Email), "This email is already registered. Try logging in.");
                return Page();
            }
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

