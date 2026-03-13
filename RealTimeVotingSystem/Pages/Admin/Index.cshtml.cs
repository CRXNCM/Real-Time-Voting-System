using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly VotingService _votingService;
    private readonly AdminAuditService _auditService;

    public IndexModel(VotingService votingService, AdminAuditService auditService)
    {
        _votingService = votingService;
        _auditService = auditService;
    }

    public int CandidateCount { get; private set; }
    public int TotalVotes { get; private set; }
    public int RecentActivityCount { get; private set; }
    public IReadOnlyList<Candidate> TopCandidates { get; private set; } = Array.Empty<Candidate>();

    public async Task OnGetAsync()
    {
        var candidates = (await _votingService.GetResultsAsync()).ToList();
        CandidateCount = candidates.Count;
        TotalVotes = candidates.Sum(c => c.VoteCount);
        TopCandidates = candidates.OrderByDescending(c => c.VoteCount).Take(5).ToList();
        var recentLogs = await _auditService.GetRecentAsync(100);
        RecentActivityCount = recentLogs.Count;
    }
}
