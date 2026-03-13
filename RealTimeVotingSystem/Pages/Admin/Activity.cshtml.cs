using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ActivityModel : PageModel
{
    private readonly AdminAuditService _auditService;

    public ActivityModel(AdminAuditService auditService)
    {
        _auditService = auditService;
    }

    public IReadOnlyList<AdminAuditLog> RecentAuditLogs { get; private set; } = Array.Empty<AdminAuditLog>();

    public async Task OnGetAsync()
    {
        RecentAuditLogs = await _auditService.GetRecentAsync(50);
    }
}
