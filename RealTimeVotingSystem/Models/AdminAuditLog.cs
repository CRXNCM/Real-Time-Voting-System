namespace RealTimeVotingSystem.Models;

public class AdminAuditLog
{
    public int Id { get; set; }
    public string AdminUsername { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; }
}
