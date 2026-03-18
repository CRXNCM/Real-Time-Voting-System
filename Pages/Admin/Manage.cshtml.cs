using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ManageModel : PageModel
{
    private readonly VotingService _votingService;
    private readonly AdminAuditService _auditService;

    public ManageModel(VotingService votingService, AdminAuditService auditService)
    {
        _votingService = votingService;
        _auditService = auditService;
    }

    [BindProperty]
    public string NewCandidateName { get; set; } = string.Empty;

    public async Task<IActionResult> OnPostAddCandidateAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewCandidateName))
        {
            await _votingService.AddCandidateAsync(NewCandidateName);
            var username = User.Identity?.Name ?? "Unknown";
            await _auditService.LogAsync(username, AdminAuditService.ActionAddCandidate, $"Added candidate: {NewCandidateName.Trim()}");
        }

        return RedirectToPage("/Admin/Manage");
    }
}
