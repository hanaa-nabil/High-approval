using HireQuestVR.Domain.Entities;
using HireQuestVR.Domain.Models;
using HireQuestVR.Domain.Models.SignalR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HireQuestVR.Infrastructure.DBContext
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ====================================
            // 1. Configure User (ApplicationUser)
            // ====================================
            builder.Entity<User>(entity =>
            {
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
            });

            // ====================================
            // 2. Configure UserPreferences
            // ====================================
            builder.Entity<UserPreferences>(entity =>
            {
                entity.HasKey(p => p.UserPreferencesId);

                entity.Property(p => p.LastUpdated)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(p => p.User)
                    .WithOne(u => u.UserPreferences)
                    .HasForeignKey<UserPreferences>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ====================================
            // 3. Configure Interview (NEW)
            // ====================================
            builder.Entity<Interview>(entity =>
            {
                entity.HasKey(i => i.Id);

                entity.Property(i => i.Name).HasMaxLength(200).IsRequired();
                entity.Property(i => i.TrackName).HasMaxLength(100).IsRequired();
                entity.Property(i => i.Difficulty).HasMaxLength(50).IsRequired();
                entity.Property(i => i.InterviewerPersonality).HasMaxLength(50).IsRequired();
                entity.Property(i => i.QuestionMode).HasMaxLength(50).IsRequired();
                entity.Property(i => i.Status).HasMaxLength(50).IsRequired();
                entity.Property(i => i.Summary).HasColumnType("nvarchar(max)");
                entity.Property(i => i.AverageScore).HasColumnType("decimal(3,1)");

                // Relationship with User
                entity.HasOne(i => i.User)
                    .WithMany()
                    .HasForeignKey(i => i.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Questions
                entity.HasMany(i => i.Questions)
                    .WithOne(q => q.Interview)
                    .HasForeignKey(q => q.InterviewId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(i => i.UserId);
                entity.HasIndex(i => i.Status);
                entity.HasIndex(i => i.CreatedAt);
            });

            // ====================================
            // 4. Configure InterviewQuestion (NEW)
            // ====================================
            builder.Entity<InterviewQuestion>(entity =>
            {
                entity.HasKey(q => q.Id);

                entity.Property(q => q.Question).HasColumnType("nvarchar(max)").IsRequired();
                entity.Property(q => q.UserAnswer).HasColumnType("nvarchar(max)");
                entity.Property(q => q.Feedback).HasColumnType("nvarchar(max)");
                entity.Property(q => q.AiFeedback).HasColumnType("nvarchar(max)");
                entity.Property(q => q.Score).HasColumnType("decimal(3,1)");

                // Relationship with Interview
                entity.HasOne(q => q.Interview)
                    .WithMany(i => i.Questions)
                    .HasForeignKey(q => q.InterviewId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(q => q.InterviewId);
                entity.HasIndex(q => q.AskedAt);
            });

            // ====================================
            // 5. Configure VRSession
            // ====================================
            builder.Entity<VRSession>(entity =>
            {
                entity.HasKey(e => e.SessionId);

                entity.Property(e => e.SessionId).HasMaxLength(50);
                entity.Property(e => e.UserId).HasMaxLength(50).IsRequired();
                entity.Property(e => e.InterviewId).HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.StartTime).IsRequired();
                entity.Property(e => e.LastActivity).IsRequired();

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.InterviewId);

                entity.Property(e => e.Metadata)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions)null)
                    )
                    .HasColumnType("nvarchar(max)");
            });

            // ====================================
            // 6. Configure SessionProgress
            // ====================================
            builder.Entity<SessionProgress>(entity =>
            {
                entity.HasKey(sp => sp.Id);
                entity.HasIndex(sp => sp.SessionId);
            });
        }

        #region DB Tables
        // Interview Tables
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<InterviewQuestion> InterviewQuestions { get; set; }

        // User & Preferences
        public DbSet<UserPreferences> UserPreferences { get; set; }

        // Session Management
        public DbSet<VRSession> Sessions { get; set; }
        public DbSet<SessionProgress> SessionProgresses { get; set; }
        #endregion
    }
}