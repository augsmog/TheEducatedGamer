using Microsoft.EntityFrameworkCore;

namespace PlatformAnalytics.GameCenter
{
    public class AnalyticsDbContext : DbContext
    {
        public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options)
            : base(options)
        {
        }

        // DbSets for your entities
        public DbSet<PlayerProfile> PlayerProfiles { get; set; }
        public DbSet<GameAssessment> GameAssessments { get; set; }
        public DbSet<PlatformConnection> PlatformConnections { get; set; }
        public DbSet<LearningInsight> LearningInsights { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure entity relationships and constraints
            modelBuilder.Entity<PlayerProfile>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<PlayerProfile>()
                .HasIndex(p => p.AnonymousId)
                .IsUnique();

            modelBuilder.Entity<GameAssessment>()
                .HasKey(g => g.Id);

            modelBuilder.Entity<PlatformConnection>()
                .HasKey(pc => pc.Id);

            modelBuilder.Entity<LearningInsight>()
                .HasKey(li => li.Id);
        }
    }

    // Entity Models
    public class PlayerProfile
    {
        public int Id { get; set; }
        public string AnonymousId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public string? LearningStyleProfile { get; set; }  // JSON serialized
        public string? BehavioralPatterns { get; set; }    // JSON serialized
    }

    public class GameAssessment
    {
        public int Id { get; set; }
        public string GameId { get; set; } = string.Empty;
        public string GameTitle { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string EducationalGrade { get; set; } = string.Empty;
        public float EducationalScore { get; set; }
        public string? AssessmentData { get; set; }  // JSON serialized full assessment
        public DateTime AssessedAt { get; set; } = DateTime.UtcNow;
    }

    public class PlatformConnection
    {
        public int Id { get; set; }
        public int PlayerProfileId { get; set; }
        public string Platform { get; set; } = string.Empty;  // GameCenter, Steam, Xbox, etc.
        public string? PlatformUserId { get; set; }
        public bool IsActive { get; set; }
        public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastSyncedAt { get; set; }
        
        // Navigation property
        public PlayerProfile? PlayerProfile { get; set; }
    }

    public class LearningInsight
    {
        public int Id { get; set; }
        public int PlayerProfileId { get; set; }
        public string InsightType { get; set; } = string.Empty;
        public string InsightData { get; set; } = string.Empty;  // JSON serialized
        public float ConfidenceScore { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation property
        public PlayerProfile? PlayerProfile { get; set; }
    }
}