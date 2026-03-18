using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RealTimeVotingSystem.Models;
using RealTimeVotingSystem.Services;

namespace RealTimeVotingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        private static string SeedVoterPasswordHash()
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes("Voter123!");
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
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

                // Seed default candidates (VoteCount updated by seed votes below)
                entity.HasData(
                    new Candidate { Id = 1, Name = "yeabsira endale", VoteCount = 12 },
                    new Candidate { Id = 2, Name = "Filmon Tekle", VoteCount = 8 },
                    new Candidate { Id = 3, Name = "Mekonnen Kebede", VoteCount = 5 }
                );
            });

            modelBuilder.Entity<Voter>(entity =>
            {
                entity.HasKey(v => v.Id);
                entity.Property(v => v.FullName).IsRequired().HasMaxLength(200);
                entity.Property(v => v.Email).HasMaxLength(200);
                entity.Property(v => v.StudentId).HasMaxLength(50);
                entity.Property(v => v.PasswordHash).HasMaxLength(500);

                var pwd = SeedVoterPasswordHash();
                var baseTime = new DateTime(2026, 3, 10, 8, 0, 0, DateTimeKind.Utc);
                entity.HasData(
                    new Voter { Id = 1, FullName = "Abebe Kebede", Email = "abebe.k@university.edu", StudentId = "STU1001", PasswordHash = pwd, RegisteredAt = baseTime },
                    new Voter { Id = 2, FullName = "Sara Mohammed", Email = "sara.m@university.edu", StudentId = "STU1002", PasswordHash = pwd, RegisteredAt = baseTime.AddHours(1) },
                    new Voter { Id = 3, FullName = "Dawit Tesfaye", Email = "dawit.t@university.edu", StudentId = "STU1003", PasswordHash = pwd, RegisteredAt = baseTime.AddHours(2) },
                    new Voter { Id = 4, FullName = "Meron Abebe", Email = "meron.a@university.edu", StudentId = "STU1004", PasswordHash = pwd, RegisteredAt = baseTime.AddHours(3) },
                    new Voter { Id = 5, FullName = "Yonas Getachew", Email = "yonas.g@university.edu", StudentId = "STU1005", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(1) },
                    new Voter { Id = 6, FullName = "Hanna Tadesse", Email = "hanna.t@university.edu", StudentId = "STU1006", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(1).AddHours(2) },
                    new Voter { Id = 7, FullName = "Ephrem Hailu", Email = "ephrem.h@university.edu", StudentId = "STU1007", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(1).AddHours(4) },
                    new Voter { Id = 8, FullName = "Tigist Bekele", Email = "tigist.b@university.edu", StudentId = "STU1008", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(1).AddHours(5) },
                    new Voter { Id = 9, FullName = "Solomon Desta", Email = "solomon.d@university.edu", StudentId = "STU1009", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(2) },
                    new Voter { Id = 10, FullName = "Rahel Assefa", Email = "rahel.a@university.edu", StudentId = "STU1010", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(2).AddHours(1) },
                    new Voter { Id = 11, FullName = "Biruk Alemu", Email = "biruk.a@university.edu", StudentId = "STU1011", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(2).AddHours(3) },
                    new Voter { Id = 12, FullName = "Marta Worku", Email = "marta.w@university.edu", StudentId = "STU1012", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(2).AddHours(4) },
                    new Voter { Id = 13, FullName = "Kaleb Negash", Email = "kaleb.n@university.edu", StudentId = "STU1013", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(3) },
                    new Voter { Id = 14, FullName = "Selamawit Girma", Email = "selam.g@university.edu", StudentId = "STU1014", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(3).AddHours(2) },
                    new Voter { Id = 15, FullName = "Daniel Yohannes", Email = "daniel.y@university.edu", StudentId = "STU1015", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(3).AddHours(5) },
                    new Voter { Id = 16, FullName = "Frehiwot Mulugeta", Email = "frehiwot.m@university.edu", StudentId = "STU1016", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(4) },
                    new Voter { Id = 17, FullName = "Samuel Tsegaye", Email = "samuel.t@university.edu", StudentId = "STU1017", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(4).AddHours(1) },
                    new Voter { Id = 18, FullName = "Bethlehem Fikadu", Email = "bethlehem.f@university.edu", StudentId = "STU1018", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(4).AddHours(3) },
                    new Voter { Id = 19, FullName = "Nathaniel Addis", Email = "nathaniel.a@university.edu", StudentId = "STU1019", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(4).AddHours(6) },
                    new Voter { Id = 20, FullName = "Lydia Hassen", Email = "lydia.h@university.edu", StudentId = "STU1020", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(5) },
                    new Voter { Id = 21, FullName = "Michael Teshome", Email = "michael.t@university.edu", StudentId = "STU1021", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(5).AddHours(2) },
                    new Voter { Id = 22, FullName = "Ruth Demissie", Email = "ruth.d@university.edu", StudentId = "STU1022", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(5).AddHours(4) },
                    new Voter { Id = 23, FullName = "Joseph Kebede", Email = "joseph.k@university.edu", StudentId = "STU1023", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(5).AddHours(5) },
                    new Voter { Id = 24, FullName = "Grace Alemu", Email = "grace.a@university.edu", StudentId = "STU1024", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(6) },
                    new Voter { Id = 25, FullName = "David Haile", Email = "david.h@university.edu", StudentId = "STU1025", PasswordHash = pwd, RegisteredAt = baseTime.AddDays(6).AddHours(1) }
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

                var voteTime = new DateTime(2026, 3, 13, 9, 0, 0, DateTimeKind.Utc);
                entity.HasData(
                    new Vote { Id = 1, CandidateId = 1, VoterId = 1, Timestamp = voteTime },
                    new Vote { Id = 2, CandidateId = 1, VoterId = 2, Timestamp = voteTime.AddMinutes(2) },
                    new Vote { Id = 3, CandidateId = 2, VoterId = 3, Timestamp = voteTime.AddMinutes(5) },
                    new Vote { Id = 4, CandidateId = 1, VoterId = 4, Timestamp = voteTime.AddMinutes(8) },
                    new Vote { Id = 5, CandidateId = 3, VoterId = 5, Timestamp = voteTime.AddMinutes(12) },
                    new Vote { Id = 6, CandidateId = 1, VoterId = 6, Timestamp = voteTime.AddMinutes(15) },
                    new Vote { Id = 7, CandidateId = 2, VoterId = 7, Timestamp = voteTime.AddMinutes(18) },
                    new Vote { Id = 8, CandidateId = 1, VoterId = 8, Timestamp = voteTime.AddMinutes(22) },
                    new Vote { Id = 9, CandidateId = 3, VoterId = 9, Timestamp = voteTime.AddMinutes(25) },
                    new Vote { Id = 10, CandidateId = 1, VoterId = 10, Timestamp = voteTime.AddMinutes(28) },
                    new Vote { Id = 11, CandidateId = 2, VoterId = 11, Timestamp = voteTime.AddMinutes(32) },
                    new Vote { Id = 12, CandidateId = 1, VoterId = 12, Timestamp = voteTime.AddMinutes(35) },
                    new Vote { Id = 13, CandidateId = 3, VoterId = 13, Timestamp = voteTime.AddMinutes(40) },
                    new Vote { Id = 14, CandidateId = 2, VoterId = 14, Timestamp = voteTime.AddMinutes(45) },
                    new Vote { Id = 15, CandidateId = 1, VoterId = 15, Timestamp = voteTime.AddMinutes(50) },
                    new Vote { Id = 16, CandidateId = 2, VoterId = 16, Timestamp = voteTime.AddMinutes(55) },
                    new Vote { Id = 17, CandidateId = 1, VoterId = 17, Timestamp = voteTime.AddMinutes(58) },
                    new Vote { Id = 18, CandidateId = 3, VoterId = 18, Timestamp = voteTime.AddHours(1) },
                    new Vote { Id = 19, CandidateId = 2, VoterId = 19, Timestamp = voteTime.AddHours(1).AddMinutes(5) },
                    new Vote { Id = 20, CandidateId = 1, VoterId = 20, Timestamp = voteTime.AddHours(1).AddMinutes(10) },
                    new Vote { Id = 21, CandidateId = 2, VoterId = 21, Timestamp = voteTime.AddHours(1).AddMinutes(15) },
                    new Vote { Id = 22, CandidateId = 3, VoterId = 22, Timestamp = voteTime.AddHours(1).AddMinutes(18) },
                    new Vote { Id = 23, CandidateId = 1, VoterId = 23, Timestamp = voteTime.AddHours(1).AddMinutes(22) },
                    new Vote { Id = 24, CandidateId = 2, VoterId = 24, Timestamp = voteTime.AddHours(1).AddMinutes(25) },
                    new Vote { Id = 25, CandidateId = 1, VoterId = 25, Timestamp = voteTime.AddHours(1).AddMinutes(30) }
                );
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