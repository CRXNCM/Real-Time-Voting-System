using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Models;

namespace RealTimeVotingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<Voter> Voters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Candidate>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                // Seed default candidates
                entity.HasData(
                    new Candidate { Id = 1, Name = "yeabsira endale", VoteCount = 0 },
                    new Candidate { Id = 2, Name = "Filmon Tekle", VoteCount = 0 },
                    new Candidate { Id = 3, Name = "Mekonnen Kebede", VoteCount = 0 }
                );
            });

            modelBuilder.Entity<Vote>(entity =>
            {
                entity.HasKey(v => v.Id);
                entity.Property(v => v.Timestamp)
                      .IsRequired();

                entity.HasOne(v => v.Candidate)
                      .WithMany(c => c.Votes)
                      .HasForeignKey(v => v.CandidateId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(v => v.Voter)
                      .WithMany()
                      .HasForeignKey(v => v.VoterId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}