using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PlatformAnalytics.GameCenter
{
    /// <summary>
    /// Analyzes GameCenter player data to generate educational and behavioral insights
    /// </summary>
    public class InsightAnalyzer
    {
        private readonly GameGenreClassifier _genreClassifier;
        private readonly AchievementPatternAnalyzer _achievementAnalyzer;
        private readonly BehaviorPredictor _behaviorPredictor;

        public InsightAnalyzer()
        {
            _genreClassifier = new GameGenreClassifier();
            _achievementAnalyzer = new AchievementPatternAnalyzer();
            _behaviorPredictor = new BehaviorPredictor();
        }

        public GameCenterInsights GenerateInsights(GameCenterPlayerData playerData)
        {
            var insights = new GameCenterInsights
            {
                GeneratedAt = DateTime.UtcNow,
                LearningStyles = AnalyzeLearningStyles(playerData),
                BehaviorPatterns = AnalyzeBehaviorPatterns(playerData),
                EngagementData = AnalyzeEngagementPatterns(playerData),
                SocialPatterns = AnalyzeSocialPatterns(playerData),
                KeyInsights = GenerateKeyInsights(playerData)
            };

            return insights;
        }

        #region Learning Style Analysis

        private LearningStyleProfile AnalyzeLearningStyles(GameCenterPlayerData data)
        {
            var profile = new LearningStyleProfile();

            // Analyze game genres for learning style indicators
            var gameGenres = _genreClassifier.ClassifyPlayerGames(data.Achievements);

            // Visual-Spatial: Puzzle games, platform games, creative games
            profile.VisualSpatialScore = CalculateVisualSpatialScore(gameGenres, data.Achievements);

            // Logical-Mathematical: Strategy games, puzzle games, simulation games
            profile.LogicalMathematicalScore = CalculateLogicalMathematicalScore(gameGenres, data.Achievements);

            // Kinesthetic: Action games, sports games, rhythm games
            profile.KinestheticScore = CalculateKinestheticScore(gameGenres, data.Achievements);

            // Interpersonal: Multiplayer achievements, social games
            profile.InterpersonalScore = CalculateInterpersonalScore(data.SocialData, data.Achievements);

            // Intrapersonal: Single-player completion, personal goals
            profile.IntrapersonalScore = CalculateIntrapersonalScore(gameGenres, data.Achievements);

            // Musical: Music/rhythm games
            profile.MusicalScore = CalculateMusicalScore(gameGenres, data.Achievements);

            // Naturalist: Exploration games, collection games
            profile.NaturalistScore = CalculateNaturalistScore(gameGenres, data.Achievements);

            // Verbal-Linguistic: Word games, story-rich games
            profile.VerbalLinguisticScore = CalculateVerbalLinguisticScore(gameGenres, data.Achievements);

            // Determine dominant style
            profile.DominantStyle = GetDominantLearningStyle(profile);
            profile.Confidence = CalculateConfidenceLevel(profile);

            return profile;
        }

        private float CalculateVisualSpatialScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            // Games that indicate visual-spatial learning
            var visualGames = new[] { "puzzle", "platform", "creative", "adventure", "simulation" };

            foreach (var genre in visualGames)
            {
                if (gameGenres.ContainsKey(genre))
                {
                    var gamesInGenre = gameGenres[genre];
                    var achievementsInGenre = achievements.Where(a =>
                        gamesInGenre.Contains(a.GameBundleId)).ToList();

                    // Higher completion rates in visual games = stronger visual-spatial preference
                    var completionRate = achievementsInGenre.Count > 0 ?
                        achievementsInGenre.Count(a => a.IsCompleted) / (float)achievementsInGenre.Count : 0f;

                    score += completionRate * GetGenreWeight(genre);
                }
            }

            // Look for specific achievement patterns that indicate visual thinking
            score += AnalyzeVisualAchievementPatterns(achievements);

            return Math.Min(1.0f, score);
        }

        private float CalculateLogicalMathematicalScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            var logicalGames = new[] { "strategy", "puzzle", "simulation", "educational" };

            foreach (var genre in logicalGames)
            {
                if (gameGenres.ContainsKey(genre))
                {
                    var gamesInGenre = gameGenres[genre];
                    var achievementsInGenre = achievements.Where(a =>
                        gamesInGenre.Contains(a.GameBundleId)).ToList();

                    var completionRate = achievementsInGenre.Count > 0 ?
                        achievementsInGenre.Count(a => a.IsCompleted) / (float)achievementsInGenre.Count : 0f;

                    score += completionRate * GetGenreWeight(genre);
                }
            }

            // Look for achievements requiring logical thinking (optimization, efficiency, etc.)
            score += AnalyzeLogicalAchievementPatterns(achievements);

            return Math.Min(1.0f, score);
        }

        private float CalculateKinestheticScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            var kinestheticGames = new[] { "action", "sports", "racing", "rhythm", "arcade" };

            foreach (var genre in kinestheticGames)
            {
                if (gameGenres.ContainsKey(genre))
                {
                    var gamesInGenre = gameGenres[genre];
                    var achievementsInGenre = achievements.Where(a =>
                        gamesInGenre.Contains(a.GameBundleId)).ToList();

                    var completionRate = achievementsInGenre.Count > 0 ?
                        achievementsInGenre.Count(a => a.IsCompleted) / (float)achievementsInGenre.Count : 0f;

                    score += completionRate * GetGenreWeight(genre);
                }
            }

            // Look for achievements requiring quick reflexes, timing, coordination
            score += AnalyzeKinestheticAchievementPatterns(achievements);

            return Math.Min(1.0f, score);
        }

        private float CalculateInterpersonalScore(SocialGameData socialData, List<AchievementData> achievements)
        {
            float score = 0f;

            if (socialData != null)
            {
                // Friend count indicates social engagement
                score += Math.Min(0.3f, socialData.FriendCount / 50f); // Cap at 50 friends for max score

                // Multiplayer game participation
                score += Math.Min(0.4f, socialData.MultiplayerGamesCount / 10f);

                // Challenge participation
                if (socialData.ParticipatesInChallenges)
                {
                    score += 0.2f;
                }
            }

            // Look for multiplayer achievements, cooperative achievements
            score += AnalyzeMultiplayerAchievementPatterns(achievements);

            return Math.Min(1.0f, score);
        }

        private float CalculateIntrapersonalScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            // Single-player focused games
            var intrapersonalGames = new[] { "rpg", "adventure", "simulation", "puzzle" };

            // High completion rates in single-player games
            var singlePlayerAchievements = achievements.Where(a =>
                !IsMultiplayerAchievement(a)).ToList();

            if (singlePlayerAchievements.Any())
            {
                var completionRate = singlePlayerAchievements.Count(a => a.IsCompleted) /
                                   (float)singlePlayerAchievements.Count;
                score += completionRate * 0.6f;
            }

            // Look for perfectionist achievements (100% completion, rare achievements)
            score += AnalyzePerfectionistPatterns(achievements);

            return Math.Min(1.0f, score);
        }

        private float CalculateMusicalScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            if (gameGenres.ContainsKey("music") || gameGenres.ContainsKey("rhythm"))
            {
                var musicGames = gameGenres.GetValueOrDefault("music", new List<string>())
                    .Concat(gameGenres.GetValueOrDefault("rhythm", new List<string>())).ToList();

                var musicAchievements = achievements.Where(a =>
                    musicGames.Contains(a.GameBundleId)).ToList();

                if (musicAchievements.Any())
                {
                    var completionRate = musicAchievements.Count(a => a.IsCompleted) /
                                       (float)musicAchievements.Count;
                    score = completionRate;
                }
            }

            return Math.Min(1.0f, score);
        }

        private float CalculateNaturalistScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            var naturalistGames = new[] { "simulation", "adventure", "exploration" };

            foreach (var genre in naturalistGames)
            {
                if (gameGenres.ContainsKey(genre))
                {
                    var gamesInGenre = gameGenres[genre];
                    var achievementsInGenre = achievements.Where(a =>
                        gamesInGenre.Contains(a.GameBundleId)).ToList();

                    var completionRate = achievementsInGenre.Count > 0 ?
                        achievementsInGenre.Count(a => a.IsCompleted) / (float)achievementsInGenre.Count : 0f;

                    score += completionRate * GetGenreWeight(genre) * 0.5f; // Lower weight as it's harder to detect
                }
            }

            // Look for collection achievements, exploration achievements
            score += AnalyzeCollectionPatterns(achievements);

            return Math.Min(1.0f, score);
        }

        private float CalculateVerbalLinguisticScore(Dictionary<string, List<string>> gameGenres, List<AchievementData> achievements)
        {
            float score = 0f;

            var verbalGames = new[] { "word", "trivia", "educational", "adventure" };

            foreach (var genre in verbalGames)
            {
                if (gameGenres.ContainsKey(genre))
                {
                    var gamesInGenre = gameGenres[genre];
                    var achievementsInGenre = achievements.Where(a =>
                        gamesInGenre.Contains(a.GameBundleId)).ToList();

                    var completionRate = achievementsInGenre.Count > 0 ?
                        achievementsInGenre.Count(a => a.IsCompleted) / (float)achievementsInGenre.Count : 0f;

                    score += completionRate * GetGenreWeight(genre);
                }
            }

            return Math.Min(1.0f, score);
        }

        #endregion

        #region Behavior Pattern Analysis

        private BehaviorPatterns AnalyzeBehaviorPatterns(GameCenterPlayerData data)
        {
            return new BehaviorPatterns
            {
                PersistenceLevel = CalculatePersistenceLevel(data.Achievements),
                ChallengeSeekingBehavior = CalculateChallengeSeeking(data.Achievements),
                CompletionOrientation = CalculateCompletionOrientation(data.Achievements),
                SocialEngagement = CalculateSocialEngagement(data.SocialData),
                ExplorationTendency = CalculateExplorationTendency(data.Achievements),
                CompetitiveNature = CalculateCompetitiveNature(data.LeaderboardData),
                CreativityIndicators = CalculateCreativityIndicators(data.Achievements),
                TimeManagement = AnalyzeTimeManagement(data.Achievements, data.GameplayMetrics)
            };
        }

        private float CalculatePersistenceLevel(List<AchievementData> achievements)
        {
            // Look for hard achievements, rare achievements, achievements requiring multiple attempts
            var hardAchievements = achievements.Where(a => IsHardAchievement(a)).ToList();

            if (!hardAchievements.Any()) return 0.5f; // Default if no hard achievements

            var completionRate = hardAchievements.Count(a => a.IsCompleted) / (float)hardAchievements.Count;
            return completionRate;
        }

        private float CalculateChallengeSeeking(List<AchievementData> achievements)
        {
            // Players who seek challenges will have achievements in difficult games
            var challengingGameAchievements = achievements.Where(a =>
                IsFromChallengingGame(a.GameBundleId)).ToList();

            return challengingGameAchievements.Count / (float)Math.Max(1, achievements.Count);
        }

        private float CalculateCompletionOrientation(List<AchievementData> achievements)
        {
            // Group by game and check completion rates per game
            var gameGroups = achievements.GroupBy(a => a.GameBundleId);
            var completionRates = gameGroups.Select(g =>
                g.Count(a => a.IsCompleted) / (float)g.Count()).ToList();

            return completionRates.Any() ? completionRates.Average() : 0f;
        }

        #endregion

        #region Engagement Analysis

        private EngagementData AnalyzeEngagementPatterns(GameCenterPlayerData data)
        {
            return new EngagementData
            {
                OverallEngagementLevel = CalculateOverallEngagement(data),
                GameDiversity = CalculateGameDiversity(data.Achievements),
                SessionConsistency = CalculateSessionConsistency(data.Achievements),
                LongTermEngagement = CalculateLongTermEngagement(data.Achievements),
                PeakActivityPeriods = IdentifyPeakActivityPeriods(data.Achievements),
                EngagementTrends = AnalyzeEngagementTrends(data.Achievements)
            };
        }

        private float CalculateOverallEngagement(GameCenterPlayerData data)
        {
            float score = 0f;

            // Recent activity
            var recentAchievements = data.Achievements.Where(a =>
                a.LastReportedDate > DateTime.UtcNow.AddDays(-30)).Count();
            score += Math.Min(0.4f, recentAchievements / 20f); // Up to 0.4 for recent activity

            // Game diversity
            var uniqueGames = data.Achievements.Select(a => a.GameBundleId).Distinct().Count();
            score += Math.Min(0.3f, uniqueGames / 10f); // Up to 0.3 for game diversity

            // Achievement completion rate
            var completionRate = data.Achievements.Count > 0 ?
                data.Achievements.Count(a => a.IsCompleted) / (float)data.Achievements.Count : 0f;
            score += completionRate * 0.3f; // Up to 0.3 for completion rate

            return Math.Min(1.0f, score);
        }

        #endregion

        #region Key Insights Generation

        private List<string> GenerateKeyInsights(GameCenterPlayerData data)
        {
            var insights = new List<string>();

            // Learning style insights
            var learningStyles = AnalyzeLearningStyles(data);
            insights.Add($"Shows strongest preference for {learningStyles.DominantStyle} learning style");

            // Behavioral insights
            var behavior = AnalyzeBehaviorPatterns(data);
            if (behavior.PersistenceLevel > 0.7f)
                insights.Add("Demonstrates high persistence through challenging content");

            if (behavior.CompletionOrientation > 0.8f)
                insights.Add("Shows strong completion orientation and goal-directed behavior");

            // Engagement insights
            var engagement = AnalyzeEngagementPatterns(data);
            if (engagement.GameDiversity > 0.7f)
                insights.Add("Enjoys diverse gaming experiences across multiple genres");

            // Social insights
            if (data.SocialData != null && data.SocialData.FriendCount > 10)
                insights.Add("Actively engages in social gaming experiences");

            // Competitive insights
            if (data.LeaderboardData.Any())
                insights.Add("Participates in competitive gaming and leaderboard challenges");

            return insights;
        }

        #endregion

        #region Helper Methods

        private float GetGenreWeight(string genre)
        {
            var weights = new Dictionary<string, float>
            {
                ["strategy"] = 1.0f,
                ["puzzle"] = 0.9f,
                ["action"] = 0.8f,
                ["adventure"] = 0.7f,
                ["simulation"] = 0.8f,
                ["sports"] = 0.6f,
                ["racing"] = 0.5f,
                ["music"] = 1.0f,
                ["rhythm"] = 1.0f,
                ["educational"] = 1.0f
            };

            return weights.GetValueOrDefault(genre, 0.5f);
        }

        private string GetDominantLearningStyle(LearningStyleProfile profile)
        {
            var scores = new Dictionary<string, float>
            {
                ["Visual-Spatial"] = profile.VisualSpatialScore,
                ["Logical-Mathematical"] = profile.LogicalMathematicalScore,
                ["Kinesthetic"] = profile.KinestheticScore,
                ["Interpersonal"] = profile.InterpersonalScore,
                ["Intrapersonal"] = profile.IntrapersonalScore,
                ["Musical"] = profile.MusicalScore,
                ["Naturalist"] = profile.NaturalistScore,
                ["Verbal-Linguistic"] = profile.VerbalLinguisticScore
            };

            return scores.OrderByDescending(kvp => kvp.Value).First().Key;
        }

        private float CalculateConfidenceLevel(LearningStyleProfile profile)
        {
            var scores = new[]
            {
                profile.VisualSpatialScore, profile.LogicalMathematicalScore,
                profile.KinestheticScore, profile.InterpersonalScore,
                profile.IntrapersonalScore, profile.MusicalScore,
                profile.NaturalistScore, profile.VerbalLinguisticScore
            };

            var max = scores.Max();
            var average = scores.Average();

            // Higher confidence if there's a clear dominant style
            return (max - average) / max;
        }

        private bool IsHardAchievement(AchievementData achievement)
        {
            // Heuristic: if achievement is not completed and has low progress, it's likely hard
            return !achievement.IsCompleted && achievement.PercentComplete < 0.1;
        }

        private bool IsFromChallengingGame(string bundleId)
        {
            // This would be populated with known challenging games
            var challengingGames = new HashSet<string>
            {
                "com.supercell.clashofclans",
                "com.king.candycrushsaga",
                // Add more challenging games
            };

            return challengingGames.Contains(bundleId);
        }

        private bool IsMultiplayerAchievement(AchievementData achievement)
        {
            // Heuristic based on achievement ID containing multiplayer keywords
            var multiplayerKeywords = new[] { "multiplayer", "coop", "pvp", "team", "guild", "clan" };
            return multiplayerKeywords.Any(keyword =>
                achievement.AchievementId.ToLower().Contains(keyword));
        }

        // Additional analysis methods would be implemented here...
        private float AnalyzeVisualAchievementPatterns(List<AchievementData> achievements) => 0f;
        private float AnalyzeLogicalAchievementPatterns(List<AchievementData> achievements) => 0f;
        private float AnalyzeKinestheticAchievementPatterns(List<AchievementData> achievements) => 0f;
        private float AnalyzeMultiplayerAchievementPatterns(List<AchievementData> achievements) => 0f;
        private float AnalyzePerfectionistPatterns(List<AchievementData> achievements) => 0f;
        private float AnalyzeCollectionPatterns(List<AchievementData> achievements) => 0f;
        private float CalculateSocialEngagement(SocialGameData socialData) => socialData?.FriendCount > 0 ? 0.7f : 0.3f;
        private float CalculateExplorationTendency(List<AchievementData> achievements) => 0.5f;
        private float CalculateCompetitiveNature(List<LeaderboardEntry> leaderboardData) => leaderboardData.Any() ? 0.8f : 0.2f;
        private float CalculateCreativityIndicators(List<AchievementData> achievements) => 0.5f;
        private float AnalyzeTimeManagement(List<AchievementData> achievements, GameplayMetrics metrics) => 0.5f;
        private float CalculateGameDiversity(List<AchievementData> achievements) =>
            achievements.Select(a => a.GameBundleId).Distinct().Count() / (float)Math.Max(1, achievements.Count);
        private float CalculateSessionConsistency(List<AchievementData> achievements) => 0.5f;
        private float CalculateLongTermEngagement(List<AchievementData> achievements) => 0.5f;
        private List<string> IdentifyPeakActivityPeriods(List<AchievementData> achievements) => new();
        private Dictionary<string, float> AnalyzeEngagementTrends(List<AchievementData> achievements) => new();
        private SocialPatterns AnalyzeSocialPatterns(GameCenterPlayerData data) => new SocialPatterns();

        #endregion
    }

    #region Additional Data Structures

    public class LearningStyleProfile
    {
        public float VisualSpatialScore { get; set; }
        public float LogicalMathematicalScore { get; set; }
        public float KinestheticScore { get; set; }
        public float InterpersonalScore { get; set; }
        public float IntrapersonalScore { get; set; }
        public float MusicalScore { get; set; }
        public float NaturalistScore { get; set; }
        public float VerbalLinguisticScore { get; set; }
        public string DominantStyle { get; set; }
        public float Confidence { get; set; }
    }

    public class BehaviorPatterns
    {
        public float PersistenceLevel { get; set; }
        public float ChallengeSeekingBehavior { get; set; }
        public float CompletionOrientation { get; set; }
        public float SocialEngagement { get; set; }
        public float ExplorationTendency { get; set; }
        public float CompetitiveNature { get; set; }
        public float CreativityIndicators { get; set; }
        public float TimeManagement { get; set; }
    }

    public class EngagementData
    {
        public float OverallEngagementLevel { get; set; }
        public float GameDiversity { get; set; }
        public float SessionConsistency { get; set; }
        public float LongTermEngagement { get; set; }
        public List<string> PeakActivityPeriods { get; set; } = new();
        public Dictionary<string, float> EngagementTrends { get; set; } = new();
    }

    public class SocialPatterns
    {
        public float SocialParticipation { get; set; }
        public float CollaborativePreference { get; set; }
        public float CompetitivePreference { get; set; }
        public float CommunityEngagement { get; set; }
    }

    #endregion
    // Achievement Pattern Analyzer class
    public class AchievementPatternAnalyzer
    {
        public float AnalyzeCompletionPatterns(List<AchievementData> achievements)
        {
            if (achievements == null || achievements.Count == 0)
                return 0f;
                
            return achievements.Count(a => a.IsCompleted) / (float)achievements.Count;
        }
        
        public Dictionary<string, float> AnalyzeGameEngagement(List<AchievementData> achievements)
        {
            var gameEngagement = new Dictionary<string, float>();
            
            var gameGroups = achievements.GroupBy(a => a.GameBundleId);
            foreach (var group in gameGroups)
            {
                var completionRate = group.Count(a => a.IsCompleted) / (float)group.Count();
                gameEngagement[group.Key] = completionRate;
            }
            
            return gameEngagement;
        }
    }
}