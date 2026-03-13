using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages;

public class AdminModel : PageModel
{
    private readonly VotingService _votingService;

    public AdminModel(VotingService votingService)
    {
        _votingService = votingService;
    }

    public IReadOnlyList<Candidate> Candidates { get; private set; } = Array.Empty<Candidate>();

    [BindProperty]
    public string NewCandidateName { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
        Candidates = await _votingService.GetResultsAsync();
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        await _votingService.ResetVotesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddCandidateAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewCandidateName))
        {
            await _votingService.AddCandidateAsync(NewCandidateName);
        }

        return RedirectToPage();
    }
}

