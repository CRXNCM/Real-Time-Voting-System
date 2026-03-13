using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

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
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<AdminAuditLog> AdminAuditLogs { get; set; }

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

            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Username)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(a => a.PasswordHash)
                      .IsRequired();

                // Seed default admin user (password: ChangeThisStrongPassword!)
                entity.HasData(
                    new AdminUser
                    {
                        Id = 1,
                        Username = "admin@voting.local",
                        PasswordHash = SimplePasswordHasher.Hash("ChangeThisStrongPassword!")
                    }
                );
            });

            modelBuilder.Entity<AdminAuditLog>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.AdminUsername).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Action).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Details).HasMaxLength(500);
                entity.Property(a => a.Timestamp).IsRequired();
            });
        }
    }
}