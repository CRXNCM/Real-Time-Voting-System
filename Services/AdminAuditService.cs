using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Data;
using RealTimeVotingSystem.Models;

namespace RealTimeVotingSystem.Services;

public class AdminAuditService
{
    public const string ActionLogin = "Login";
    public const string ActionResetVotes = "ResetVotes";
    public const string ActionAddCandidate = "AddCandidate";
    public const string ActionRemoveCandidate = "RemoveCandidate";
    public const string ActionRenameCandidate = "RenameCandidate";

    private readonly ApplicationDbContext _db;

    public AdminAuditService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task LogAsync(string adminUsername, string action, string? details = null)
    {
        _db.AdminAuditLogs.Add(new AdminAuditLog
        {
            AdminUsername = adminUsername,
            Action = action,
            Details = details,
            Timestamp = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetRecentAsync(int count = 20)
    {
        return await _db.AdminAuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(count)
            .ToListAsync();
    }
}
