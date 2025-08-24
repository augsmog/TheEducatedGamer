using System;
using System.Threading.Tasks;
using PlatformAnalytics.GameCenter;

namespace GameCenterAnalyticsDemo.Demos  // Add .Demos to avoid conflict
{
    /// <summary>
    /// Demo application showing how to use the GameCenter Analytics Engine
    /// This can be run independently and later integrated into any player profile system
    /// </summary>
    class Program
    {
    private static GameCenterAnalyticsEngine? _analyticsEngine;
        
        static async Task Main(string[] args)
        {
            Console.WriteLine("🎮 GameCenter Analytics Engine Demo");
            Console.WriteLine("===================================\n");
            
            await RunDemo();
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        
        static async Task RunDemo()
        {
            try
            {
                // Step 1: Initialize the analytics engine
                Console.WriteLine("1. Initializing GameCenter Analytics Engine...");
                
                var config = new GameCenterAnalyticsEngine.EngineConfig
                {
                    RequireParentalConsent = true,
                    AnonymizeData = true,
                    DataRetentionDays = 90,
                    DataRefreshHours = 24,
                    CollectAchievements = true,
                    CollectLeaderboards = true,
                    CollectGameTime = true,
                    CollectSocialData = false // Start with basic data collection
                };
                
                _analyticsEngine = new GameCenterAnalyticsEngine(config);
                
                // Subscribe to events
                _analyticsEngine.OnPlayerDataCollected += OnPlayerDataCollected;
                _analyticsEngine.OnInsightsGenerated += OnInsightsGenerated;
                _analyticsEngine.OnError += OnError;
                _analyticsEngine.OnAuthStatusChanged += OnAuthStatusChanged;
                
                Console.WriteLine("✅ Engine initialized successfully");
                Console.WriteLine($"📱 Anonymous Player ID: {_analyticsEngine.AnonymousPlayerId}\n");
                
                // Step 2: Request access to GameCenter
                Console.WriteLine("2. Requesting GameCenter access...");
                Console.WriteLine("   (This would normally show authentication UI to the user)");
                
                var parentEmail = "parent@example.com"; // In real app, get from user input
                var accessGranted = await _analyticsEngine.RequestAccessAsync(parentEmail);
                
                if (!accessGranted)
                {
                    Console.WriteLine("❌ Access to GameCenter was not granted");
                    return;
                }
                
                Console.WriteLine("✅ GameCenter access granted");
                Console.WriteLine("✅ Parental consent obtained");
                Console.WriteLine("✅ Data collection started\n");
                
                // Step 3: Generate insights
                Console.WriteLine("3. Generating player insights...");
                var insights = await _analyticsEngine.GetPlayerInsightsAsync();
                
                if (insights != null)
                {
                    DisplayInsights(insights);
                }
                
                // Step 4: Export standardized profile
                Console.WriteLine("\n4. Exporting standardized player profile...");
                var playerProfile = await _analyticsEngine.ExportPlayerProfileAsync();
                
                if (playerProfile != null)
                {
                    DisplayPlayerProfile(playerProfile);
                }
                
                // Step 5: Show integration possibilities
                Console.WriteLine("\n5. Integration Examples:");
                ShowIntegrationExamples(playerProfile ?? new StandardizedPlayerProfile(), insights ?? new GameCenterInsights());
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Demo failed: {ex.Message}");
            }
        }
        
        #region Event Handlers
        
        static void OnPlayerDataCollected(GameCenterPlayerData data)
        {
            Console.WriteLine("📊 Player data collected:");
            Console.WriteLine($"   • Total Achievements: {data.Achievements?.Count ?? 0}");
            Console.WriteLine($"   • Completed Achievements: {data.Achievements?.Count(a => a.IsCompleted) ?? 0}");
            Console.WriteLine($"   • Games Played: {data.Achievements?.Select(a => a.GameBundleId).Distinct().Count() ?? 0}");
            Console.WriteLine($"   • Leaderboard Entries: {data.LeaderboardData?.Count ?? 0}");
            Console.WriteLine($"   • Data Collected At: {data.CollectedAt}");
        }
        
        static void OnInsightsGenerated(GameCenterInsights insights)
        {
            Console.WriteLine("🧠 New insights generated:");
            Console.WriteLine($"   • Dominant Learning Style: {insights.LearningStyles?.DominantStyle ?? "Unknown"}");
            Console.WriteLine($"   • Engagement Level: {insights.EngagementData?.OverallEngagementLevel:P0}");
            Console.WriteLine($"   • Key Insights Count: {insights.KeyInsights?.Count ?? 0}");
        }
        
        static void OnError(string error)
        {
            Console.WriteLine($"⚠️  Error: {error}");
        }
        
        static void OnAuthStatusChanged(AuthenticationStatus status)
        {
            Console.WriteLine($"🔐 Authentication Status: {status}");
        }
        
        #endregion
        
        #region Display Methods
        
        static void DisplayInsights(GameCenterInsights insights)
        {
            Console.WriteLine("🧠 LEARNING INSIGHTS ANALYSIS");
            Console.WriteLine("────────────────────────────");
            
            // Learning Styles
            if (insights.LearningStyles != null)
            {
                Console.WriteLine("\n📚 Learning Style Profile:");
                Console.WriteLine($"   Dominant Style: {insights.LearningStyles.DominantStyle}");
                Console.WriteLine($"   Confidence: {insights.LearningStyles.Confidence:P0}");
                Console.WriteLine("\n   Detailed Breakdown:");
                Console.WriteLine($"   • Visual-Spatial: {insights.LearningStyles.VisualSpatialScore:P0}");
                Console.WriteLine($"   • Logical-Mathematical: {insights.LearningStyles.LogicalMathematicalScore:P0}");
                Console.WriteLine($"   • Kinesthetic: {insights.LearningStyles.KinestheticScore:P0}");
                Console.WriteLine($"   • Interpersonal: {insights.LearningStyles.InterpersonalScore:P0}");
                Console.WriteLine($"   • Intrapersonal: {insights.LearningStyles.IntrapersonalScore:P0}");
                Console.WriteLine($"   • Musical: {insights.LearningStyles.MusicalScore:P0}");
                Console.WriteLine($"   • Naturalist: {insights.LearningStyles.NaturalistScore:P0}");
                Console.WriteLine($"   • Verbal-Linguistic: {insights.LearningStyles.VerbalLinguisticScore:P0}");
            }
            
            // Behavior Patterns
            if (insights.BehaviorPatterns != null)
            {
                Console.WriteLine("\n🎯 Behavioral Patterns:");
                Console.WriteLine($"   • Persistence Level: {insights.BehaviorPatterns.PersistenceLevel:P0}");
                Console.WriteLine($"   • Challenge Seeking: {insights.BehaviorPatterns.ChallengeSeekingBehavior:P0}");
                Console.WriteLine($"   • Completion Orientation: {insights.BehaviorPatterns.CompletionOrientation:P0}");
                Console.WriteLine($"   • Social Engagement: {insights.BehaviorPatterns.SocialEngagement:P0}");
                Console.WriteLine($"   • Exploration Tendency: {insights.BehaviorPatterns.ExplorationTendency:P0}");
                Console.WriteLine($"   • Competitive Nature: {insights.BehaviorPatterns.CompetitiveNature:P0}");
                Console.WriteLine($"   • Creativity Indicators: {insights.BehaviorPatterns.CreativityIndicators:P0}");
                Console.WriteLine($"   • Time Management: {insights.BehaviorPatterns.TimeManagement:P0}");
            }
            
            // Engagement Data
            if (insights.EngagementData != null)
            {
                Console.WriteLine("\n📈 Engagement Analysis:");
                Console.WriteLine($"   • Overall Engagement: {insights.EngagementData.OverallEngagementLevel:P0}");
                Console.WriteLine($"   • Game Diversity: {insights.EngagementData.GameDiversity:P0}");
                Console.WriteLine($"   • Session Consistency: {insights.EngagementData.SessionConsistency:P0}");
                Console.WriteLine($"   • Long-term Engagement: {insights.EngagementData.LongTermEngagement:P0}");
            }
            
            // Key Insights
            if (insights.KeyInsights?.Any() == true)
            {
                Console.WriteLine("\n💡 Key Insights:");
                foreach (var insight in insights.KeyInsights)
                {
                    Console.WriteLine($"   • {insight}");
                }
            }
        }
        
        static void DisplayPlayerProfile(StandardizedPlayerProfile profile)
        {
            Console.WriteLine("👤 STANDARDIZED PLAYER PROFILE");
            Console.WriteLine("────────────────────────────");
            Console.WriteLine($"Player ID: {profile.PlayerId}");
            Console.WriteLine($"Platform: {profile.Platform}");
            Console.WriteLine($"Last Updated: {profile.LastUpdated}");
            
            if (profile.RawDataSummary?.Any() == true)
            {
                Console.WriteLine("\n📊 Data Summary:");
                foreach (var kvp in profile.RawDataSummary)
                {
                    Console.WriteLine($"   • {kvp.Key}: {kvp.Value}");
                }
            }
        }
        
        static void ShowIntegrationExamples(StandardizedPlayerProfile profile, GameCenterInsights insights)
        {
            Console.WriteLine("🔗 INTEGRATION POSSIBILITIES");
            Console.WriteLine("──────────────────────────");
            
            Console.WriteLine("\n1. 📧 Parent Email Report:");
            GenerateParentEmailExample(insights);
            
            Console.WriteLine("\n2. 🎓 Educator Dashboard:");
            GenerateEducatorDashboardExample(insights);
            
            Console.WriteLine("\n3. 📱 Mobile App Integration:");
            GenerateMobileAppExample(profile);
            
            Console.WriteLine("\n4. 🔮 Predictive Analytics:");
            GeneratePredictiveAnalyticsExample(insights);
            
            Console.WriteLine("\n5. 🎯 Personalized Recommendations:");
            GenerateRecommendationsExample(insights);
        }
        
        static void GenerateParentEmailExample(GameCenterInsights insights)
        {
            Console.WriteLine("   Sample parent email content:");
            Console.WriteLine("   ┌─────────────────────────────────────────────┐");
            Console.WriteLine("   │ 📱 Weekly Gaming Insights for Your Child    │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine($"   │ Dominant Learning Style: {insights?.LearningStyles?.DominantStyle ?? "Visual-Spatial"}        │");
            Console.WriteLine($"   │ Engagement Level: {insights?.EngagementData?.OverallEngagementLevel:P0} (High)          │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine("   │ 💡 This Week's Insights:                    │");
            Console.WriteLine("   │ • Shows strong problem-solving persistence  │");
            Console.WriteLine("   │ • Prefers collaborative gaming experiences  │");
            Console.WriteLine("   │ • Demonstrates creative thinking patterns   │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine("   │ 🎯 Recommended Activities:                  │");
            Console.WriteLine("   │ • Try building projects together            │");
            Console.WriteLine("   │ • Encourage puzzle-solving games           │");
            Console.WriteLine("   │ • Consider group learning activities        │");
            Console.WriteLine("   └─────────────────────────────────────────────┘");
        }
        
        static void GenerateEducatorDashboardExample(GameCenterInsights insights)
        {
            Console.WriteLine("   Educator dashboard widget:");
            Console.WriteLine("   ┌─────────────────────────────────────────────┐");
            Console.WriteLine("   │ 🎓 Student Learning Profile                 │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine($"   │ Primary Style: {insights?.LearningStyles?.DominantStyle ?? "Kinesthetic"}              │");
            Console.WriteLine($"   │ Persistence: {insights?.BehaviorPatterns?.PersistenceLevel:P0}                    │");
            Console.WriteLine($"   │ Collaboration: {insights?.BehaviorPatterns?.SocialEngagement:P0}                │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine("   │ 📚 Teaching Recommendations:                │");
            Console.WriteLine("   │ • Use hands-on learning activities          │");
            Console.WriteLine("   │ • Incorporate movement into lessons         │");
            Console.WriteLine("   │ • Provide group project opportunities       │");
            Console.WriteLine("   │ • Use visual aids and manipulatives        │");
            Console.WriteLine("   └─────────────────────────────────────────────┘");
        }
        
        static void GenerateMobileAppExample(StandardizedPlayerProfile profile)
        {
            Console.WriteLine("   Mobile app JSON integration:");
            Console.WriteLine("   ```json");
            Console.WriteLine("   {");
            Console.WriteLine($"     \"playerId\": \"{profile?.PlayerId ?? "anonymous_123"}\",");
            Console.WriteLine($"     \"platform\": \"{profile?.Platform ?? "GameCenter"}\",");
            Console.WriteLine("     \"learningProfile\": {");
            Console.WriteLine($"       \"dominantStyle\": \"{profile?.LearningStyleProfile?.DominantStyle ?? "Visual-Spatial"}\",");
            Console.WriteLine($"       \"confidence\": {profile?.LearningStyleProfile?.Confidence ?? 0.85f}");
            Console.WriteLine("     },");
            Console.WriteLine("     \"behaviorIndicators\": {");
            Console.WriteLine($"       \"persistence\": {profile?.BehavioralPatterns?.PersistenceLevel ?? 0.78f},");
            Console.WriteLine($"       \"creativity\": {profile?.BehavioralPatterns?.CreativityIndicators ?? 0.65f}");
            Console.WriteLine("     }");
            Console.WriteLine("   }");
            Console.WriteLine("   ```");
        }
        
        static void GeneratePredictiveAnalyticsExample(GameCenterInsights insights)
        {
            // Simulate academic predictions
            var stemAptitude = 0.75f; // Would come from BehaviorPredictor
            var creativePotential = 0.68f;
            var socialSkills = 0.82f;
            
            Console.WriteLine("   Academic performance predictions:");
            Console.WriteLine("   ┌─────────────────────────────────────────────┐");
            Console.WriteLine("   │ 🔮 Predictive Learning Analytics            │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine($"   │ STEM Aptitude: {stemAptitude:P0} (Strong)              │");
            Console.WriteLine($"   │ Creative Potential: {creativePotential:P0} (Good)        │");
            Console.WriteLine($"   │ Social Skills: {socialSkills:P0} (Excellent)          │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine("   │ 🎯 Predicted Success Areas:                 │");
            Console.WriteLine("   │ • Mathematics and Logic                     │");
            Console.WriteLine("   │ • Collaborative Projects                    │");
            Console.WriteLine("   │ • Problem-based Learning                    │");
            Console.WriteLine("   │ • Technology Integration                    │");
            Console.WriteLine("   └─────────────────────────────────────────────┘");
        }
        
        static void GenerateRecommendationsExample(GameCenterInsights insights)
        {
            Console.WriteLine("   Personalized learning recommendations:");
            Console.WriteLine("   ┌─────────────────────────────────────────────┐");
            Console.WriteLine("   │ 🎯 Personalized Learning Path               │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine("   │ 📚 Recommended Learning Activities:          │");
            Console.WriteLine("   │ • Interactive science simulations          │");
            Console.WriteLine("   │ • Collaborative coding projects            │");
            Console.WriteLine("   │ • Mathematical puzzle challenges           │");
            Console.WriteLine("   │ • Creative building exercises              │");
            Console.WriteLine("   │                                             │");
            Console.WriteLine("   │ 🛠️  Suggested Tools & Resources:            │");
            Console.WriteLine("   │ • Scratch programming environment          │");
            Console.WriteLine("   │ • Khan Academy interactive lessons         │");
            Console.WriteLine("   │ • Minecraft Education Edition              │");
            Console.WriteLine("   │ • Group project management tools           │");
            Console.WriteLine("   └─────────────────────────────────────────────┘");
        }
        
        #endregion
        
        #region Demo Data Simulation
        
        // In a real implementation, this would come from actual GameCenter API calls
        // For demo purposes, we can simulate some data to show the insights
        static void SimulateGameCenterData()
        {
            Console.WriteLine("🎮 Simulating GameCenter data for demo...");
            
            // This would normally be populated by actual GameCenter API calls
            // but for demo purposes, we can show what the output would look like
        }
        
        #endregion
    }
    
    /// <summary>
    /// Extension methods for easier integration with external systems
    /// </summary>
    public static class GameCenterAnalyticsExtensions
    {
        /// <summary>
        /// Convert insights to JSON for API integration
        /// </summary>
        public static string ToJson(this GameCenterInsights insights)
        {
            return System.Text.Json.JsonSerializer.Serialize(insights, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });
        }
        
        /// <summary>
        /// Convert standardized profile to JSON for API integration
        /// </summary>
        public static string ToJson(this StandardizedPlayerProfile profile)
        {
            return System.Text.Json.JsonSerializer.Serialize(profile, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });
        }
        
        /// <summary>
        /// Generate a summary report for parents
        /// </summary>
        public static string GenerateParentReport(this GameCenterInsights insights, string childName = "Your child")
        {
            var report = $"📱 Gaming Insights Report for {childName}\n";
            report += $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n";
            
            if (insights.LearningStyles != null)
            {
                report += $"🧠 Learning Style: {insights.LearningStyles.DominantStyle}\n";
                report += $"Confidence Level: {insights.LearningStyles.Confidence:P0}\n\n";
            }
            
            if (insights.KeyInsights?.Any() == true)
            {
                report += "💡 Key Insights:\n";
                foreach (var insight in insights.KeyInsights)
                {
                    report += $"• {insight}\n";
                }
                report += "\n";
            }
            
            if (insights.BehaviorPatterns != null)
            {
                report += "🎯 Behavioral Strengths:\n";
                if (insights.BehaviorPatterns.PersistenceLevel > 0.7f)
                    report += "• Shows excellent persistence through challenges\n";
                if (insights.BehaviorPatterns.SocialEngagement > 0.7f)
                    report += "• Enjoys collaborative activities\n";
                if (insights.BehaviorPatterns.CreativityIndicators > 0.7f)
                    report += "• Demonstrates creative problem-solving\n";
                if (insights.BehaviorPatterns.CompletionOrientation > 0.7f)
                    report += "• Goal-oriented and completion-focused\n";
            }
            
            return report;
        }
        
        /// <summary>
        /// Generate recommendations for educators
        /// </summary>
        public static List<string> GenerateEducatorRecommendations(this GameCenterInsights insights)
        {
            var recommendations = new List<string>();
            
            if (insights.LearningStyles?.DominantStyle != null)
            {
                switch (insights.LearningStyles.DominantStyle)
                {
                    case "Visual-Spatial":
                        recommendations.Add("Use visual aids, diagrams, and spatial representations");
                        recommendations.Add("Incorporate art, maps, and graphic organizers");
                        break;
                        
                    case "Logical-Mathematical":
                        recommendations.Add("Provide logical puzzles and pattern recognition activities");
                        recommendations.Add("Use mathematical concepts and systematic approaches");
                        break;
                        
                    case "Kinesthetic":
                        recommendations.Add("Include hands-on activities and movement");
                        recommendations.Add("Use manipulatives and physical demonstrations");
                        break;
                        
                    case "Interpersonal":
                        recommendations.Add("Facilitate group work and collaborative projects");
                        recommendations.Add("Encourage peer learning and discussion");
                        break;
                        
                    case "Intrapersonal":
                        recommendations.Add("Provide independent work opportunities");
                        recommendations.Add("Encourage self-reflection and personal goal setting");
                        break;
                }
            }
            
            if (insights.BehaviorPatterns != null)
            {
                if (insights.BehaviorPatterns.ChallengeSeekingBehavior > 0.7f)
                {
                    recommendations.Add("Provide appropriately challenging tasks");
                    recommendations.Add("Offer advanced or extension activities");
                }
                
                if (insights.BehaviorPatterns.CreativityIndicators > 0.7f)
                {
                    recommendations.Add("Encourage creative expression and open-ended projects");
                    recommendations.Add("Provide opportunities for innovative problem-solving");
                }
            }
            
            return recommendations;
        }
    }
}