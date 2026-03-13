using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class MaintenanceModel : PageModel
{
    private readonly VotingService _votingService;
    private readonly AdminAuditService _auditService;

    public MaintenanceModel(VotingService votingService, AdminAuditService auditService)
    {
        _votingService = votingService;
        _auditService = auditService;
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        await _votingService.ResetVotesAsync();
        var username = User.Identity?.Name ?? "Unknown";
        await _auditService.LogAsync(username, AdminAuditService.ActionResetVotes, "All votes reset to zero.");
        return RedirectToPage("/Admin/Maintenance");
    }
}
