using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RealTimeVotingSystem.Pages;

public class LogoutModel : PageModel
{
    public IActionResult OnGet()
    {
        Response.Cookies.Delete("VoterId");
        Response.Cookies.Delete("VoterName");

        return RedirectToPage("/Index");
    }
}

