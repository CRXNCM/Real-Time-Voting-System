using Microsoft.AspNetCore.SignalR;
using RealTimeVotingSystem.Services;
using System.Collections.Concurrent;

namespace RealTimeVotingSystem.Hubs
{
    public class VotingHub : Hub
    {
        private static readonly ConcurrentDictionary<string, bool> VotedConnections = new();
        private readonly VotingService _votingService;

        public VotingHub(VotingService votingService)
        {
            _votingService = votingService;
        }

        /// <summary>
        /// Client calls this to cast a vote for a candidate.
        /// The service handles persistence and broadcasting.
        /// One vote is allowed per SignalR connection, and only for registered voters.
        /// </summary>
        public async Task Vote(int candidateId)
        {
            var httpContext = Context.GetHttpContext();
            int? voterId = null;

            if (httpContext != null)
            {
                if (httpContext.Request.Cookies.TryGetValue("VoterId", out var voterIdValue) &&
                    int.TryParse(voterIdValue, out var parsedId))
                {
                    voterId = parsedId;
                }
                else
                {
                    await Clients.Caller.SendAsync("VoteFailed", "Please sign up before voting.");
                    return;
                }
            }

            if (VotedConnections.ContainsKey(Context.ConnectionId))
            {
                await Clients.Caller.SendAsync("VoteFailed", "You have already voted in this session.");
                return;
            }

            var success = await _votingService.VoteAsync(candidateId, voterId);

            if (!success)
            {
                await Clients.Caller.SendAsync("VoteFailed", "Invalid candidate.");
                return;
            }

            VotedConnections[Context.ConnectionId] = true;
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            VotedConnections.TryRemove(Context.ConnectionId, out _);
            return base.OnDisconnectedAsync(exception);
        }
    }
}