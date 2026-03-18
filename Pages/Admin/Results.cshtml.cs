using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ResultsModel : PageModel
{
    private readonly VotingService _votingService;
    private readonly AdminAuditService _auditService;

    public ResultsModel(VotingService votingService, AdminAuditService auditService)
    {
        _votingService = votingService;
        _auditService = auditService;
    }

    public IReadOnlyList<Candidate> Candidates { get; private set; } = Array.Empty<Candidate>();

    public async Task OnGetAsync()
    {
        Candidates = await _votingService.GetResultsAsync();
    }

    public async Task<IActionResult> OnPostRenameCandidateAsync(int candidateId, string newName)
    {
        var (updated, oldName, updatedName) = await _votingService.RenameCandidateAsync(candidateId, newName);
        if (updated && !string.IsNullOrEmpty(oldName) && !string.IsNullOrEmpty(updatedName))
        {
            var username = User.Identity?.Name ?? "Unknown";
            await _auditService.LogAsync(username, AdminAuditService.ActionRenameCandidate, $"Renamed candidate: {oldName} → {updatedName}");
        }

        return RedirectToPage("/Admin/Results");
    }

    public async Task<IActionResult> OnPostRemoveCandidateAsync(int candidateId)
    {
        var (removed, candidateName) = await _votingService.RemoveCandidateAsync(candidateId);
        if (removed && !string.IsNullOrEmpty(candidateName))
        {
            var username = User.Identity?.Name ?? "Unknown";
            await _auditService.LogAsync(username, AdminAuditService.ActionRemoveCandidate, $"Removed candidate: {candidateName}");
        }

        return RedirectToPage("/Admin/Results");
    }
}
