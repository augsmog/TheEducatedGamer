using System;
using System.Collections.Generic;

namespace PlatformAnalytics.GameCenter
{
    // Data models for Educational Assessment Engine
    
    public class GameEducationalAssessment
    {
        public string GameId { get; set; } = string.Empty;
        public string GameTitle { get; set; } = string.Empty;
        public DateTime AssessmentDate { get; set; }
        public EducationalGrade EducationalGrade { get; set; } = new();
        public List<LearningObjective> LearningObjectives { get; set; } = new();
        public SkillDevelopmentAnalysis SkillDevelopment { get; set; } = new();
        public Dictionary<string, float> LearningStyleAlignment { get; set; } = new();
        public DevelopmentalBenefits DevelopmentalBenefits { get; set; } = new();
        public List<EducationalFramework> EducationalFrameworks { get; set; } = new();
        public CurriculumAlignment? CurriculumAlignment { get; set; }
        public PeerReviews? PeerReviews { get; set; }
        public List<EducationalConcern> EducationalConcerns { get; set; } = new();
        public ParentGuidance ParentGuidance { get; set; } = new();
        public List<EducatorRecommendation> EducatorRecommendations { get; set; } = new();
        public DateTime LastUpdated { get; set; }
        public float ConfidenceScore { get; set; }
    }

    public class EducationalGrade
    {
        public enum Grade { APlus, A, AMinus, BPlus, B, BMinus, CPlus, C, CMinus, DPlus, D, F, Unknown }
        
        public Grade OverallGrade { get; set; }
        public float NumericalScore { get; set; }
        public float CoreEducationalValue { get; set; }
        public float SkillDevelopmentValue { get; set; }
        public float EngagementQuality { get; set; }
        public float AgeAppropriateness { get; set; }
        public float InnovationValue { get; set; }
    }

    public class LearningObjective
    {
        public string ObjectiveId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string BloomLevel { get; set; } = string.Empty;
        public float Strength { get; set; }
    }

    public class SkillDevelopmentAnalysis
    {
        public Dictionary<string, float> CognitiveSkills { get; set; } = new();
        public Dictionary<string, float> MotorSkills { get; set; } = new();
        public Dictionary<string, float> SocialSkills { get; set; } = new();
        public Dictionary<string, float> EmotionalSkills { get; set; } = new();
        public Dictionary<string, float> CreativeSkills { get; set; } = new();
        public Dictionary<string, float> ProblemSolvingSkills { get; set; } = new();
        public Dictionary<string, float> CommunicationSkills { get; set; } = new();
        public Dictionary<string, float> DigitalLiteracySkills { get; set; } = new();
    }

    public class DevelopmentalBenefits
    {
        public List<string> CognitiveBenefits { get; set; } = new();
        public List<string> SocialBenefits { get; set; } = new();
        public List<string> EmotionalBenefits { get; set; } = new();
        public List<string> PhysicalBenefits { get; set; } = new();
    }

    public class EducationalFramework
    {
        public string FrameworkName { get; set; } = string.Empty;
        public float AlignmentScore { get; set; }
        public List<string> AlignedStandards { get; set; } = new();
    }

    public class CurriculumAlignment
    {
        public Dictionary<string, float> SubjectAlignment { get; set; } = new();
        public List<string> GradeAppropriateness { get; set; } = new();
        public List<string> Standards { get; set; } = new();
    }

    public class PeerReviews
    {
        public int ReviewCount { get; set; }
        public float AverageRating { get; set; }
        public List<string> TopComments { get; set; } = new();
    }

    public class EducationalConcern
    {
        public string ConcernType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Mitigation { get; set; } = string.Empty;
    }

    public class ParentGuidance
    {
        public AgeRange RecommendedAgeRange { get; set; } = new();
        public PlaytimeRecommendations PlaytimeRecommendations { get; set; } = new();
        public List<string> EducationalConversationStarters { get; set; } = new();
        public List<SupplementaryActivity> SupplementaryActivities { get; set; } = new();
        public List<string> WhatToWatchFor { get; set; } = new();
        public List<string> DiscussionQuestions { get; set; } = new();
        public List<string> RealWorldConnections { get; set; } = new();
        public List<string> RedFlags { get; set; } = new();
    }

    public class AgeRange
    {
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        
        public AgeRange() { }
        public AgeRange(int min, int max)
        {
            MinAge = min;
            MaxAge = max;
        }
    }

    public class PlaytimeRecommendations
    {
        public int MinutesPerDay { get; set; }
        public int MinutesPerWeek { get; set; }
        public string Guidance { get; set; } = string.Empty;
    }

    public class SupplementaryActivity
    {
        public string ActivityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Materials { get; set; } = string.Empty;
        public int EstimatedMinutes { get; set; }
    }

    public class EducatorRecommendation
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImplementationDifficulty { get; set; } = string.Empty;
        public string TimeRequired { get; set; } = string.Empty;
        public List<string> Materials { get; set; } = new();
    }

    public class EducationalPortfolioAnalysis
    {
        public float OverallEducationalValue { get; set; }
        public Dictionary<string, float> LearningStyleCoverage { get; set; } = new();
        public SkillDevelopmentProfile SkillDevelopmentProfile { get; set; } = new();
        public Dictionary<string, float> CurriculumCoverage { get; set; } = new();
        public DevelopmentalAlignment DevelopmentalAlignment { get; set; } = new();
        public List<PortfolioRecommendation> Recommendations { get; set; } = new();
        public List<LearningGap> GapsAndOpportunities { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
    }

    public class SkillDevelopmentProfile
    {
        public Dictionary<string, float> SkillLevels { get; set; } = new();
        public List<string> Strengths { get; set; } = new();
        public List<string> AreasForGrowth { get; set; } = new();
    }

    public class DevelopmentalAlignment
    {
        public float AlignmentScore { get; set; }
        public List<string> AlignedAreas { get; set; } = new();
        public List<string> MisalignedAreas { get; set; } = new();
    }

    public class PortfolioRecommendation
    {
        public string RecommendationType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Rationale { get; set; } = string.Empty;
        public int Priority { get; set; }
    }

    public class LearningGap
    {
        public string GapType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> RecommendedGames { get; set; } = new();
    }

    public class GameRecommendation
    {
        public GameInfo Game { get; set; } = new();
        public GameEducationalAssessment Assessment { get; set; } = new();
        public float MatchScore { get; set; }
        public string RecommendationReason { get; set; } = string.Empty;
    }

    // FIXED: Changed MinEducationalGrade from string to EducationalGrade.Grade
    public class EducationalSearchCriteria
    {
        public int ChildAge { get; set; }
        public List<string> DesiredSubjects { get; set; } = new();
        public List<string> LearningStyles { get; set; } = new();
        public EducationalGrade.Grade MinEducationalGrade { get; set; } = EducationalGrade.Grade.C;  // FIXED: Now using Grade enum
        public int MaxPlaytimeMinutes { get; set; }
        public List<string> ExcludedContent { get; set; } = new();
    }

    public class GameInfo
    {
        public string GameId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string AgeRating { get; set; } = string.Empty;
        public List<string> GameMechanics { get; set; } = new();
        public List<EducationalFramework> EducationalFrameworks { get; set; } = new();
        public DateTime LastAnalyzed { get; set; }
    }

    // Supporting classes for the assessment engine
    public class GameDatabaseManager
    {
        public async Task<GameInfo?> GetGameInfoAsync(string gameId)
        {
            // Mock implementation
            await Task.Delay(10);
            return null;
        }

        public async Task QueueGameForAnalysisAsync(string gameId)
        {
            await Task.Delay(10);
        }

        public async Task<List<GameInfo>> SearchGamesAsync(EducationalSearchCriteria criteria)
        {
            await Task.Delay(10);
            return new List<GameInfo>();
        }
    }

    public class EducationalFrameworkAnalyzer
    {
        public List<EducationalFramework> AnalyzeFrameworkAlignment(GameInfo gameInfo)
        {
            return new List<EducationalFramework>();
        }
    }

    public class LearningStyleMapper
    {
        public Dictionary<string, float> MapGameToLearningStyles(GameInfo gameInfo)
        {
            return new Dictionary<string, float>
            {
                ["Visual-Spatial"] = 0.7f,
                ["Logical-Mathematical"] = 0.5f,
                ["Kinesthetic"] = 0.3f
            };
        }
    }

    public class ChildDevelopmentAssessor
    {
        public DevelopmentalBenefits AssessDevelopmentalImpact(GameInfo gameInfo, int childAge)
        {
            return new DevelopmentalBenefits();
        }
    }

    public class CurriculumAlignmentEngine
    {
        public async Task<CurriculumAlignment> AnalyzeCurriculumAlignmentAsync(GameInfo gameInfo)
        {
            await Task.Delay(10);
            return new CurriculumAlignment();
        }
    }

    public class PeerReviewAggregator
    {
        public async Task<PeerReviews> GetEducationalReviewsAsync(string gameId)
        {
            await Task.Delay(10);
            return new PeerReviews();
        }
    }
}