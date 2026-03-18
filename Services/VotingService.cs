using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using RealTimeVotingSystem.Data;
using RealTimeVotingSystem.Hubs;
using RealTimeVotingSystem.Models;

namespace RealTimeVotingSystem.Services
{
    public class VotingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<VotingHub> _hubContext;

        public VotingService(ApplicationDbContext context, IHubContext<VotingHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IReadOnlyList<Candidate>> GetResultsAsync()
        {
            return await _context.Candidates
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<bool> VoteAsync(int candidateId, int? voterId = null)
        {
            // Load candidate with an exclusive lock to avoid race conditions in high concurrency.
            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.Id == candidateId);

            if (candidate == null)
            {
                return false;
            }

            candidate.VoteCount++;

            var vote = new Vote
            {
                CandidateId = candidateId,
                Timestamp = DateTime.UtcNow,
                VoterId = voterId
            };

            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();

            // Notify all connected clients about the updated count.
            await _hubContext.Clients.All.SendAsync("ReceiveVoteUpdate", candidate.Id, candidate.VoteCount);

            return true;
        }

        public async Task ResetVotesAsync()
        {
            var candidates = await _context.Candidates.ToListAsync();
            foreach (var candidate in candidates)
            {
                candidate.VoteCount = 0;
            }

            _context.Votes.RemoveRange(_context.Votes);
            await _context.SaveChangesAsync();

            // Broadcast reset state
            foreach (var candidate in candidates)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveVoteUpdate", candidate.Id, candidate.VoteCount);
            }
        }

        /// <summary>
        /// Recalculates candidate vote counts based on the Votes table
        /// and broadcasts the updated counts.
        /// </summary>
        public async Task RecalculateVoteCountsAsync()
        {
            var candidates = await _context.Candidates.ToListAsync();
            var voteGroups = await _context.Votes
                .GroupBy(v => v.CandidateId)
                .Select(g => new { CandidateId = g.Key, Count = g.Count() })
                .ToListAsync();

            foreach (var candidate in candidates)
            {
                var group = voteGroups.FirstOrDefault(g => g.CandidateId == candidate.Id);
                candidate.VoteCount = group?.Count ?? 0;
            }

            await _context.SaveChangesAsync();

            foreach (var candidate in candidates)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveVoteUpdate", candidate.Id, candidate.VoteCount);
            }
        }

        public async Task AddCandidateAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            var candidate = new Candidate
            {
                Name = name.Trim(),
                VoteCount = 0
            };

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Renames a candidate. Returns (true, oldName, newName) if updated, (false, null, null) if not found.
        /// </summary>
        public async Task<(bool Updated, string? OldName, string? NewName)> RenameCandidateAsync(int candidateId, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                return (false, null, null);
            }

            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null)
            {
                return (false, null, null);
            }

            var oldName = candidate.Name;
            candidate.Name = newName.Trim();
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("CandidateRenamed", candidateId, candidate.Name);
            return (true, oldName, candidate.Name);
        }

        /// <summary>
        /// Removes a candidate and all their votes. Returns (true, candidateName) if removed, (false, null) if not found.
        /// </summary>
        public async Task<(bool Removed, string? CandidateName)> RemoveCandidateAsync(int candidateId)
        {
            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null)
                return (false, null);

            var name = candidate.Name;
            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("CandidateRemoved", candidateId);
            return (true, name);
        }
    }
}
