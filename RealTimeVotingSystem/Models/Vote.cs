using System;

namespace RealTimeVotingSystem.Models
{
    public class Vote
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public DateTime Timestamp { get; set; }
        public int? VoterId { get; set; }

        public Candidate Candidate { get; set; }
        public Voter? Voter { get; set; }
    }
}