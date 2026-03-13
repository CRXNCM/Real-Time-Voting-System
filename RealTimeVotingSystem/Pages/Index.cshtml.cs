using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages;

public class IndexModel : PageModel
{
    private readonly VotingService _votingService;

    public IndexModel(VotingService votingService)
    {
        _votingService = votingService;
    }

    public IReadOnlyList<Candidate> Candidates { get; private set; } = Array.Empty<Candidate>();

    public async Task OnGetAsync()
    {
        Candidates = await _votingService.GetResultsAsync();
    }
}
