using Microsoft.EntityFrameworkCore;
using System;

namespace PlatformAnalytics.GameCenter
{
    public class AnalyticsDbContext : DbContext
    {
        public DbSet<PlayerProfile> PlayerProfiles { get; set; }
        public DbSet<GamingSnapshot> GamingSnapshots { get; set; }
        public DbSet<LearningInsight> LearningInsights { get; set; }
        public DbSet<GameAssessment> GameAssessments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Use SQLite - database file will be in the project directory
                optionsBuilder.UseSqlite("Data Source=educated_gamer.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PlayerProfile configuration
            modelBuilder.Entity<PlayerProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.AnonymousId).IsUnique();
                entity.Property(e => e.AnonymousId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            });

            // GamingSnapshot configuration
            modelBuilder.Entity<GamingSnapshot>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Platform).HasMaxLength(50);
                entity.Property(e => e.DataType).HasMaxLength(50);
                entity.Property(e => e.RawData).HasColumnType("TEXT");
                entity.Property(e => e.CollectedAt).HasDefaultValueSql("datetime('now')");
                entity.HasOne(e => e.Player)
                    .WithMany(p => p.GamingSnapshots)
                    .HasForeignKey(e => e.PlayerId);
            });

            // LearningInsight configuration
            modelBuilder.Entity<LearningInsight>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DominantStyle).HasMaxLength(100);
                entity.Property(e => e.Insights).HasColumnType("TEXT");
                entity.Property(e => e.GeneratedAt).HasDefaultValueSql("datetime('now')");
                entity.HasOne(e => e.Player)
                    .WithMany(p => p.LearningInsights)
                    .HasForeignKey(e => e.PlayerId);
            });

            // GameAssessment configuration
            modelBuilder.Entity<GameAssessment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.GameId).IsUnique();
                entity.Property(e => e.GameId).HasMaxLength(255);
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.EducationalGrade).HasMaxLength(5);
                entity.Property(e => e.AgeRange).HasMaxLength(20);
                entity.Property(e => e.AssessmentData).HasColumnType("TEXT");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            });
        }
    }

    // Entity Models
    public class PlayerProfile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string AnonymousId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<GamingSnapshot> GamingSnapshots { get; set; } = new List<GamingSnapshot>();
        public ICollection<LearningInsight> LearningInsights { get; set; } = new List<LearningInsight>();
    }

    public class GamingSnapshot
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PlayerId { get; set; }
        public string Platform { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        public string RawData { get; set; } = string.Empty;
        public DateTime CollectedAt { get; set; } = DateTime.UtcNow;
        public PlayerProfile Player { get; set; } = null!;
    }

    public class LearningInsight
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PlayerId { get; set; }
        public string DominantStyle { get; set; } = string.Empty;
        public float ConfidenceScore { get; set; }
        public string Insights { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public PlayerProfile Player { get; set; } = null!;
    }

    public class GameAssessment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string GameId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string EducationalGrade { get; set; } = string.Empty;
        public string AgeRange { get; set; } = string.Empty;
        public string[] Subjects { get; set; } = Array.Empty<string>();
        public string AssessmentData { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}