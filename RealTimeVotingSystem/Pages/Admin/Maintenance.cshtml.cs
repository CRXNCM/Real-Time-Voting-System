using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Data;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class MaintenanceModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly VotingService _votingService;
    private readonly AdminAuditService _auditService;

    public MaintenanceModel(ApplicationDbContext db, VotingService votingService, AdminAuditService auditService)
    {
        _db = db;
        _votingService = votingService;
        _auditService = auditService;
    }

    public int TotalCandidates { get; private set; }
    public int TotalVoters { get; private set; }
    public int TotalVotes { get; private set; }
    public DateTime? LastVoteTimestamp { get; private set; }
    public IReadOnlyList<AdminAuditLog> RecentAuditLogs { get; private set; } = Array.Empty<AdminAuditLog>();

    public async Task OnGetAsync()
    {
        TotalCandidates = await _db.Candidates.CountAsync();
        TotalVoters = await _db.Voters.CountAsync();
        TotalVotes = await _db.Votes.CountAsync();

        LastVoteTimestamp = await _db.Votes
            .OrderByDescending(v => v.Timestamp)
            .Select(v => (DateTime?)v.Timestamp)
            .FirstOrDefaultAsync();

        RecentAuditLogs = await _auditService.GetRecentAsync(20);
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        await _votingService.ResetVotesAsync();
        var username = User.Identity?.Name ?? "Unknown";
        await _auditService.LogAsync(username, AdminAuditService.ActionResetVotes, "All votes reset to zero.");
        return RedirectToPage("/Admin/Maintenance");
    }

    public async Task<IActionResult> OnPostRecalculateCountsAsync()
    {
        await _votingService.RecalculateVoteCountsAsync();
        var username = User.Identity?.Name ?? "Unknown";
        await _auditService.LogAsync(username, "RecalculateCounts", "Recalculated candidate vote counts from raw votes.");
        return RedirectToPage("/Admin/Maintenance");
    }

    public async Task<IActionResult> OnPostClearAuditLogAsync()
    {
        var allLogs = await _db.AdminAuditLogs.ToListAsync();
        _db.AdminAuditLogs.RemoveRange(allLogs);
        await _db.SaveChangesAsync();

        var username = User.Identity?.Name ?? "Unknown";
        await _auditService.LogAsync(username, "ClearAuditLog", "Cleared admin audit log.");
        return RedirectToPage("/Admin/Maintenance");
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        await _votingService.ResetVotesAsync();
        var username = User.Identity?.Name ?? "Unknown";
        await _auditService.LogAsync(username, AdminAuditService.ActionResetVotes, "All votes reset to zero.");
        return RedirectToPage("/Admin/Maintenance");
    }
}
