using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
// using GameKit; // iOS-specific, commented for Windows

namespace PlatformAnalytics.GameCenter
{
    #region Authentication Component
    
    /// <summary>
    /// Handles GameCenter authentication with proper error handling and consent flow
    /// </summary>
    public class GameCenterAuthenticator
    {
        public event Action<AuthenticationResult> OnAuthenticationComplete;
        
        public async Task<AuthenticationResult> AuthenticateAsync()
        {
            try
            {
                // Check if GameCenter is available
                if (!GKLocalPlayer.Local.IsAuthenticated)
                {
                    // Trigger authentication UI
                    var authenticated = await AuthenticateWithGameCenterAsync();
                    
                    if (authenticated)
                    {
                        var result = new AuthenticationResult
                        {
                            Success = true,
                            PlayerId = GKLocalPlayer.Local.PlayerID
                        };
                        
                        OnAuthenticationComplete?.Invoke(result);
                        return result;
                    }
                    else
                    {
                        var result = new AuthenticationResult
                        {
                            Success = false,
                            Error = "User cancelled authentication or GameCenter unavailable"
                        };
                        
                        OnAuthenticationComplete?.Invoke(result);
                        return result;
                    }
                }
                else
                {
                    // Already authenticated
                    var result = new AuthenticationResult
                    {
                        Success = true,
                        PlayerId = GKLocalPlayer.Local.PlayerID
                    };
                    
                    OnAuthenticationComplete?.Invoke(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                var result = new AuthenticationResult
                {
                    Success = false,
                    Error = ex.Message
                };
                
                OnAuthenticationComplete?.Invoke(result);
                return result;
            }
        }
        
        private async Task<bool> AuthenticateWithGameCenterAsync()
        {
            var tcs = new TaskCompletionSource<bool>();
            
            GKLocalPlayer.Local.SetAuthenticateHandler((viewController, error) =>
            {
                if (error != null)
                {
                    Console.WriteLine($"GameCenter authentication error: {error.LocalizedDescription}");
                    tcs.SetResult(false);
                }
                else if (viewController != null)
                {
                    // Present the authentication view controller
                    // In a real app, you'd present this to the user
                    Console.WriteLine("GameCenter authentication UI should be presented");
                    // For this example, we'll simulate successful authentication
                    tcs.SetResult(true);
                }
                else
                {
                    // Already authenticated or authentication completed
                    tcs.SetResult(GKLocalPlayer.Local.IsAuthenticated);
                }
            });
            
            return await tcs.Task;
        }
    }
    
    #endregion
    
    #region Data Storage Component
    
    /// <summary>
    /// Handles secure storage of GameCenter data with privacy compliance
    /// </summary>
    public class DataStorage
    {
        private readonly int _retentionDays;
        private readonly bool _anonymizeData;
        private readonly string _storageDirectory;
        
        public DataStorage(int retentionDays, bool anonymizeData)
        {
            _retentionDays = retentionDays;
            _anonymizeData = anonymizeData;
            _storageDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PlatformAnalytics", "GameCenter");
            
            Directory.CreateDirectory(_storageDirectory);
        }
        
        public string GetOrCreateAnonymousId()
        {
            var idFile = Path.Combine(_storageDirectory, "anonymous_id.txt");
            
            if (File.Exists(idFile))
            {
                return File.ReadAllText(idFile);
            }
            else
            {
                var newId = Guid.NewGuid().ToString("N")[..12]; // Short anonymous ID
                File.WriteAllText(idFile, newId);
                return newId;
            }
        }
        
        public async Task StorePlayerDataAsync(string anonymousId, GameCenterPlayerData data)
        {
            try
            {
                if (_anonymizeData)
                {
                    data = AnonymizePlayerData(data);
                }
                
                var fileName = $"player_data_{anonymousId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";
                var filePath = Path.Combine(_storageDirectory, fileName);
                
                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var json = JsonSerializer.Serialize(data, jsonOptions);
                await File.WriteAllTextAsync(filePath, json);
                
                // Clean up old files
                await CleanupOldDataAsync(anonymousId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to store player data: {ex.Message}");
                throw;
            }
        }
        
        public async Task StoreInsightsAsync(string anonymousId, GameCenterInsights insights)
        {
            try
            {
                var fileName = $"insights_{anonymousId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";
                var filePath = Path.Combine(_storageDirectory, fileName);
                
                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var json = JsonSerializer.Serialize(insights, jsonOptions);
                await File.WriteAllTextAsync(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to store insights: {ex.Message}");
                throw;
            }
        }
        
        public async Task<GameCenterPlayerData> GetLatestPlayerDataAsync(string anonymousId)
        {
            try
            {
                var pattern = $"player_data_{anonymousId}_*.json";
                var files = Directory.GetFiles(_storageDirectory, pattern);
                
                if (files.Length == 0) return null;
                
                // Get the most recent file
                var latestFile = files.OrderByDescending(f => File.GetCreationTime(f)).First();
                
                var json = await File.ReadAllTextAsync(latestFile);
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                return JsonSerializer.Deserialize<GameCenterPlayerData>(json, jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve player data: {ex.Message}");
                return null;
            }
        }
        
        public async Task<GameCenterInsights> GetLatestInsightsAsync(string anonymousId)
        {
            try
            {
                var pattern = $"insights_{anonymousId}_*.json";
                var files = Directory.GetFiles(_storageDirectory, pattern);
                
                if (files.Length == 0) return null;
                
                var latestFile = files.OrderByDescending(f => File.GetCreationTime(f)).First();
                
                var json = await File.ReadAllTextAsync(latestFile);
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                return JsonSerializer.Deserialize<GameCenterInsights>(json, jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve insights: {ex.Message}");
                return null;
            }
        }
        
        public async Task DeletePlayerDataAsync(string anonymousId)
        {
            try
            {
                var patterns = new[]
                {
                    $"player_data_{anonymousId}_*.json",
                    $"insights_{anonymousId}_*.json"
                };
                
                foreach (var pattern in patterns)
                {
                    var files = Directory.GetFiles(_storageDirectory, pattern);
                    foreach (var file in files)
                    {
                        File.Delete(file);
                    }
                }
                
                Console.WriteLine($"Deleted all data for player {anonymousId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to delete player data: {ex.Message}");
                throw;
            }
        }
        
        private GameCenterPlayerData AnonymizePlayerData(GameCenterPlayerData data)
        {
            // Create a copy and anonymize sensitive data
            var anonymized = new GameCenterPlayerData
            {
                CollectedAt = data.CollectedAt,
                PlayerId = "anonymous", // Remove actual player ID
                Achievements = data.Achievements?.Select(a => new AchievementData
                {
                    AchievementId = HashString(a.AchievementId), // Hash achievement IDs
                    IsCompleted = a.IsCompleted,
                    PercentComplete = a.PercentComplete,
                    LastReportedDate = a.LastReportedDate,
                    GameBundleId = HashString(a.GameBundleId) // Hash game bundle IDs
                }).ToList(),
                LeaderboardData = data.LeaderboardData?.Select(l => new LeaderboardEntry
                {
                    LeaderboardId = HashString(l.LeaderboardId),
                    Score = l.Score,
                    Rank = l.Rank,
                    Date = l.Date,
                    GameBundleId = HashString(l.GameBundleId)
                }).ToList(),
                GameplayMetrics = data.GameplayMetrics,
                SocialData = data.SocialData != null ? new SocialGameData
                {
                    FriendCount = data.SocialData.FriendCount,
                    MultiplayerGamesCount = data.SocialData.MultiplayerGamesCount,
                    ParticipatesInChallenges = data.SocialData.ParticipatesInChallenges
                    // Don't store actual friend information
                } : null
            };
            
            return anonymized;
        }
        
        private string HashString(string input)
        {
            // Simple hash for anonymization (in production, use a proper crypto hash)
            return $"hash_{input.GetHashCode():X}";
        }
        
        private async Task CleanupOldDataAsync(string anonymousId)
        {
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-_retentionDays);
                var patterns = new[]
                {
                    $"player_data_{anonymousId}_*.json",
                    $"insights_{anonymousId}_*.json"
                };
                
                foreach (var pattern in patterns)
                {
                    var files = Directory.GetFiles(_storageDirectory, pattern);
                    foreach (var file in files)
                    {
                        if (File.GetCreationTime(file) < cutoffDate)
                        {
                            File.Delete(file);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to cleanup old data: {ex.Message}");
            }
        }
    }
    
    #endregion
    
    #region Parental Consent Manager
    
    /// <summary>
    /// Handles parental consent requests and management
    /// </summary>
    public class ParentalConsentManager
    {
        public async Task<ConsentResult> RequestConsentAsync(ConsentRequest request)
        {
            try
            {
                // In a real implementation, this would:
                // 1. Send email to parent with consent form
                // 2. Create secure consent link
                // 3. Handle consent response
                // 4. Store consent record
                
                // For this demo, we'll simulate the consent process
                Console.WriteLine($"Consent request sent to: {request.ParentEmail}");
                Console.WriteLine($"Platform: {request.Platform}");
                Console.WriteLine($"Data types: {string.Join(", ", request.DataTypes)}");
                Console.WriteLine($"Purpose: {request.Purpose}");
                Console.WriteLine($"Retention: {request.RetentionPeriod} days");
                
                // Simulate consent granted (in real app, this would be async)
                var consentId = Guid.NewGuid().ToString();
                var expiryDate = DateTime.UtcNow.AddYears(1); // Consent valid for 1 year
                
                await StoreConsentRecordAsync(consentId, request, true, expiryDate);
                
                return new ConsentResult
                {
                    Granted = true,
                    ConsentId = consentId,
                    ExpiryDate = expiryDate
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Consent request failed: {ex.Message}");
                return new ConsentResult
                {
                    Granted = false
                };
            }
        }
        
        private async Task StoreConsentRecordAsync(string consentId, ConsentRequest request, 
            bool granted, DateTime expiryDate)
        {
            // Store consent record securely
            var consentRecord = new
            {
                ConsentId = consentId,
                ChildId = request.ChildId,
                Platform = request.Platform,
                ParentEmail = request.ParentEmail,
                DataTypes = request.DataTypes,
                Purpose = request.Purpose,
                RetentionPeriod = request.RetentionPeriod,
                Granted = granted,
                GrantedAt = DateTime.UtcNow,
                ExpiryDate = expiryDate
            };
            
            // In production, store this in a secure database
            var json = JsonSerializer.Serialize(consentRecord, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            
            var consentDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PlatformAnalytics", "Consent");
            Directory.CreateDirectory(consentDir);
            
            var fileName = $"consent_{consentId}.json";
            var filePath = Path.Combine(consentDir, fileName);
            
            await File.WriteAllTextAsync(filePath, json);
        }
    }
    
    public class ConsentRequest
    {
        public string Platform { get; set; }
        public string ChildId { get; set; }
        public string ParentEmail { get; set; }
        public List<string> DataTypes { get; set; }
        public string Purpose { get; set; }
        public int RetentionPeriod { get; set; }
    }
    
    #endregion
    
    #region Game Genre Classifier
    
    /// <summary>
    /// Classifies games into genres based on bundle IDs and achievement patterns
    /// </summary>
    public class GameGenreClassifier
    {
        private readonly Dictionary<string, List<string>> _knownGameGenres;
        
        public GameGenreClassifier()
        {
            _knownGameGenres = InitializeKnownGames();
        }
        
        public Dictionary<string, List<string>> ClassifyPlayerGames(List<AchievementData> achievements)
        {
            var gamesByGenre = new Dictionary<string, List<string>>();
            var uniqueGames = achievements.Select(a => a.GameBundleId).Distinct();
            
            foreach (var game in uniqueGames)
            {
                var genres = ClassifyGame(game);
                foreach (var genre in genres)
                {
                    if (!gamesByGenre.ContainsKey(genre))
                        gamesByGenre[genre] = new List<string>();
                    
                    if (!gamesByGenre[genre].Contains(game))
                        gamesByGenre[genre].Add(game);
                }
            }
            
            return gamesByGenre;
        }
        
        private List<string> ClassifyGame(string bundleId)
        {
            // Check known games first
            foreach (var genre in _knownGameGenres.Keys)
            {
                if (_knownGameGenres[genre].Contains(bundleId))
                {
                    return new List<string> { genre };
                }
            }
            
            // Use heuristics based on bundle ID
            var lowerId = bundleId.ToLower();
            var genres = new List<string>();
            
            if (lowerId.Contains("puzzle") || lowerId.Contains("match"))
                genres.Add("puzzle");
            
            if (lowerId.Contains("action") || lowerId.Contains("shooter"))
                genres.Add("action");
                
            if (lowerId.Contains("strategy") || lowerId.Contains("war") || lowerId.Contains("empire"))
                genres.Add("strategy");
                
            if (lowerId.Contains("music") || lowerId.Contains("rhythm") || lowerId.Contains("beat"))
                genres.Add("music");
                
            if (lowerId.Contains("sport") || lowerId.Contains("football") || lowerId.Contains("basketball"))
                genres.Add("sports");
                
            if (lowerId.Contains("adventure") || lowerId.Contains("quest"))
                genres.Add("adventure");
                
            if (lowerId.Contains("simulation") || lowerId.Contains("sim") || lowerId.Contains("farm"))
                genres.Add("simulation");
                
            if (lowerId.Contains("racing") || lowerId.Contains("car") || lowerId.Contains("drive"))
                genres.Add("racing");
                
            if (lowerId.Contains("rpg") || lowerId.Contains("role"))
                genres.Add("rpg");
                
            if (lowerId.Contains("educational") || lowerId.Contains("learn") || lowerId.Contains("math"))
                genres.Add("educational");
            
            return genres.Any() ? genres : new List<string> { "unknown" };
        }
        
        private Dictionary<string, List<string>> InitializeKnownGames()
        {
            return new Dictionary<string, List<string>>
            {
                ["puzzle"] = new List<string>
                {
                    "com.king.candycrushsaga",
                    "com.ea.game.tetris2011_row",
                    "com.zeptolab.ctr.ads",
                    "com.rovio.angrybirdsmatch",
                    "com.playrix.homescapes"
                },
                ["action"] = new List<string>
                {
                    "com.supercell.clashofclans",
                    "com.activision.callofduty.shooter",
                    "com.ea.game.pvzheroes_row",
                    "com.halfbrick.fruitninjafree",
                    "com.ubisoft.rainbowsix.siege"
                },
                ["strategy"] = new List<string>
                {
                    "com.supercell.clashofclans",
                    "com.riotgames.leagueoflegends.teamfighttactics",
                    "com.blizzard.starcraft2",
                    "com.firaxis.civvi",
                    "com.ea.game.simcity_row"
                },
                ["music"] = new List<string>
                {
                    "com.harmonixmusic.rockband",
                    "com.smule.singkaraoke",
                    "com.noodlecake.pianotiles2",
                    "com.spotify.client",
                    "com.beatgames.beatsaber"
                },
                ["sports"] = new List<string>
                {
                    "com.ea.gp.fifamobile",
                    "com.ea.gp.nhlmobile",
                    "com.miniclip.eightballpool",
                    "com.supercell.clashroyale",
                    "com.nintendo.mario.tennis"
                },
                ["educational"] = new List<string>
                {
                    "com.duolingo.duolingoapp",
                    "com.khanacademy.khanacademyapp",
                    "com.elevateapp.elevate",
                    "com.luminosity.lumosity",
                    "com.scratchteam.scratchjr"
                },
                ["simulation"] = new List<string>
                {
                    "com.ea.game.simcity_row",
                    "com.supercell.hayday",
                    "com.playrix.township",
                    "com.microsoft.flightsimulator",
                    "com.mojang.minecraftpe"
                }
            };
        }
    }
    
    #endregion
    
    #region Behavior Predictor
    
    /// <summary>
    /// Predicts learning behaviors and academic performance indicators from gaming data
    /// </summary>
    public class BehaviorPredictor
    {
        public AcademicPredictions PredictAcademicPerformance(GameCenterPlayerData data)
        {
            var predictions = new AcademicPredictions();
            
            // STEM Aptitude Prediction
            predictions.STEMAptitude = PredictSTEMAptitude(data);
            
            // Creative Potential
            predictions.CreativePotential = PredictCreativePotential(data);
            
            // Social Skills
            predictions.SocialSkills = PredictSocialSkills(data);
            
            // Executive Function
            predictions.ExecutiveFunction = PredictExecutiveFunction(data);
            
            // Attention Span
            predictions.AttentionSpan = PredictAttentionSpan(data);
            
            // Problem Solving Approach
            predictions.ProblemSolvingStyle = PredictProblemSolvingStyle(data);
            
            return predictions;
        }
        
        private float PredictSTEMAptitude(GameCenterPlayerData data)
        {
            float score = 0f;
            
            // Strategy and puzzle game performance
            var logicalGames = data.Achievements.Where(a => 
                IsLogicalGame(a.GameBundleId)).ToList();
            
            if (logicalGames.Any())
            {
                var completionRate = logicalGames.Count(a => a.IsCompleted) / (float)logicalGames.Count;
                score += completionRate * 0.4f;
            }
            
            // Complex achievement completion (indicates systematic thinking)
            var complexAchievements = data.Achievements.Where(a => 
                IsComplexAchievement(a)).ToList();
            
            if (complexAchievements.Any())
            {
                var completionRate = complexAchievements.Count(a => a.IsCompleted) / (float)complexAchievements.Count;
                score += completionRate * 0.3f;
            }
            
            // High leaderboard performance in analytical games
            var analyticalLeaderboards = data.LeaderboardData.Where(l => 
                IsAnalyticalGame(l.GameBundleId)).ToList();
            
            if (analyticalLeaderboards.Any())
            {
                var avgRankPercentile = analyticalLeaderboards.Average(l => 
                    Math.Max(0, 1.0f - (l.Rank / 100.0f))); // Top ranks = higher percentile
                score += avgRankPercentile * 0.3f;
            }
            
            return Math.Min(1.0f, score);
        }
        
        private float PredictCreativePotential(GameCenterPlayerData data)
        {
            float score = 0f;
            
            // Creative games performance
            var creativeGames = data.Achievements.Where(a => 
                IsCreativeGame(a.GameBundleId)).ToList();
            
            if (creativeGames.Any())
            {
                var engagementLevel = creativeGames.Count / (float)Math.Max(1, data.Achievements.Count);
                score += engagementLevel * 0.5f;
            }
            
            // Variety in game genres (indicates openness to new experiences)
            var uniqueGenres = GetUniqueGenres(data.Achievements);
            score += Math.Min(0.3f, uniqueGenres.Count / 8.0f); // Max score if 8+ genres
            
            // Exploration achievements
            var explorationAchievements = data.Achievements.Where(a => 
                IsExplorationAchievement(a)).ToList();
            
            if (explorationAchievements.Any())
            {
                var completionRate = explorationAchievements.Count(a => a.IsCompleted) / 
                                   (float)explorationAchievements.Count;
                score += completionRate * 0.2f;
            }
            
            return Math.Min(1.0f, score);
        }
        
        private float PredictSocialSkills(GameCenterPlayerData data)
        {
            float score = 0f;
            
            if (data.SocialData != null)
            {
                // Friend count (normalized)
                score += Math.Min(0.3f, data.SocialData.FriendCount / 50.0f);
                
                // Multiplayer engagement
                score += Math.Min(0.4f, data.SocialData.MultiplayerGamesCount / 10.0f);
                
                // Challenge participation
                if (data.SocialData.ParticipatesInChallenges)
                {
                    score += 0.2f;
                }
            }
            
            // Cooperative achievements
            var cooperativeAchievements = data.Achievements.Where(a => 
                IsCooperativeAchievement(a)).ToList();
            
            if (cooperativeAchievements.Any())
            {
                var completionRate = cooperativeAchievements.Count(a => a.IsCompleted) / 
                                   (float)cooperativeAchievements.Count;
                score += completionRate * 0.1f;
            }
            
            return Math.Min(1.0f, score);
        }
        
        private float PredictExecutiveFunction(GameCenterPlayerData data)
        {
            float score = 0f;
            
            // Long-term goal completion (games with many achievements)
            var longTermGames = data.Achievements.GroupBy(a => a.GameBundleId)
                .Where(g => g.Count() >= 10) // Games with 10+ achievements
                .ToList();
            
            if (longTermGames.Any())
            {
                var avgCompletionRate = longTermGames.Average(g => 
                    g.Count(a => a.IsCompleted) / (float)g.Count());
                score += avgCompletionRate * 0.4f;
            }
            
            // Consistent gaming pattern (regular achievement earning)
            score += AnalyzeConsistencyPattern(data.Achievements) * 0.3f;
            
            // Complex achievement completion
            var complexAchievements = data.Achievements.Where(a => 
                RequiresPlanning(a)).ToList();
            
            if (complexAchievements.Any())
            {
                var completionRate = complexAchievements.Count(a => a.IsCompleted) / 
                                   (float)complexAchievements.Count;
                score += completionRate * 0.3f;
            }
            
            return Math.Min(1.0f, score);
        }
        
        private float PredictAttentionSpan(GameCenterPlayerData data)
        {
            float score = 0f;
            
            // Long-session games (games that typically require sustained attention)
            var focusGames = data.Achievements.Where(a => 
                RequiresSustainedAttention(a.GameBundleId)).ToList();
            
            if (focusGames.Any())
            {
                var engagementLevel = focusGames.Count / (float)Math.Max(1, data.Achievements.Count);
                score += engagementLevel * 0.5f;
            }
            
            // Achievement completion in detail-oriented games
            var detailGames = data.Achievements.Where(a => 
                IsDetailOrientedGame(a.GameBundleId)).ToList();
            
            if (detailGames.Any())
            {
                var completionRate = detailGames.Count(a => a.IsCompleted) / (float)detailGames.Count;
                score += completionRate * 0.3f;
            }
            
            // Perfectionist achievements (100% completion, rare achievements)
            var perfectionistAchievements = data.Achievements.Where(a => 
                IsPerfectionistAchievement(a)).ToList();
            
            if (perfectionistAchievements.Any())
            {
                var completionRate = perfectionistAchievements.Count(a => a.IsCompleted) / 
                                   (float)perfectionistAchievements.Count;
                score += completionRate * 0.2f;
            }
            
            return Math.Min(1.0f, score);
        }
        
        private string PredictProblemSolvingStyle(GameCenterPlayerData data)
        {
            var scores = new Dictionary<string, float>();
            
            // Analytical: Strategy and puzzle games
            var analyticalGames = data.Achievements.Where(a => 
                IsAnalyticalGame(a.GameBundleId)).ToList();
            scores["Analytical"] = analyticalGames.Any() ? 
                analyticalGames.Count(a => a.IsCompleted) / (float)analyticalGames.Count : 0f;
            
            // Creative: Creative and exploration games
            var creativeGames = data.Achievements.Where(a => 
                IsCreativeGame(a.GameBundleId)).ToList();
            scores["Creative"] = creativeGames.Any() ? 
                creativeGames.Count(a => a.IsCompleted) / (float)creativeGames.Count : 0f;
            
            // Trial-and-Error: Action games with high retry mechanics
            var trialErrorGames = data.Achievements.Where(a => 
                IsTrialErrorGame(a.GameBundleId)).ToList();
            scores["Trial-and-Error"] = trialErrorGames.Any() ? 
                trialErrorGames.Count(a => a.IsCompleted) / (float)trialErrorGames.Count : 0f;
            
            // Systematic: Games requiring methodical approach
            var systematicGames = data.Achievements.Where(a => 
                IsSystematicGame(a.GameBundleId)).ToList();
            scores["Systematic"] = systematicGames.Any() ? 
                systematicGames.Count(a => a.IsCompleted) / (float)systematicGames.Count : 0f;
            
            return scores.OrderByDescending(kvp => kvp.Value).First().Key;
        }
        
        #region Helper Methods
        
        private bool IsLogicalGame(string bundleId) => 
            bundleId.ToLower().Contains("strategy") || 
            bundleId.ToLower().Contains("puzzle") || 
            bundleId.ToLower().Contains("chess");
            
        private bool IsComplexAchievement(AchievementData achievement) => 
            achievement.AchievementId.ToLower().Contains("master") || 
            achievement.AchievementId.ToLower().Contains("expert") ||
            achievement.PercentComplete < 0.1; // Rare achievements
            
        private bool IsAnalyticalGame(string bundleId) => IsLogicalGame(bundleId);
        
        private bool IsCreativeGame(string bundleId) => 
            bundleId.ToLower().Contains("creative") || 
            bundleId.ToLower().Contains("build") || 
            bundleId.ToLower().Contains("craft");
            
        private List<string> GetUniqueGenres(List<AchievementData> achievements)
        {
            var classifier = new GameGenreClassifier();
            var gamesByGenre = classifier.ClassifyPlayerGames(achievements);
            return gamesByGenre.Keys.ToList();
        }
        
        private bool IsExplorationAchievement(AchievementData achievement) => 
            achievement.AchievementId.ToLower().Contains("explore") || 
            achievement.AchievementId.ToLower().Contains("discover");
            
        private bool IsCooperativeAchievement(AchievementData achievement) => 
            achievement.AchievementId.ToLower().Contains("coop") || 
            achievement.AchievementId.ToLower().Contains("team");
            
        private bool RequiresPlanning(AchievementData achievement) => 
            achievement.AchievementId.ToLower().Contains("campaign") || 
            achievement.AchievementId.ToLower().Contains("complete");
            
        private float AnalyzeConsistencyPattern(List<AchievementData> achievements)
        {
            if (achievements.Count < 10) return 0.5f; // Not enough data
            
            var datesWithAchievements = achievements
                .Where(a => a.LastReportedDate > DateTime.MinValue)
                .GroupBy(a => a.LastReportedDate.Date)
                .Count();
            
            var totalDays = achievements
                .Where(a => a.LastReportedDate > DateTime.MinValue)
                .Select(a => a.LastReportedDate.Date)
                .Distinct()
                .Count();
                
            return totalDays > 0 ? Math.Min(1.0f, datesWithAchievements / (float)totalDays) : 0.5f;
        }
        
        private bool RequiresSustainedAttention(string bundleId) => 
            bundleId.ToLower().Contains("rpg") || 
            bundleId.ToLower().Contains("strategy") || 
            bundleId.ToLower().Contains("simulation");
            
        private bool IsDetailOrientedGame(string bundleId) => 
            bundleId.ToLower().Contains("puzzle") || 
            bundleId.ToLower().Contains("hidden") || 
            bundleId.ToLower().Contains("detective");
            
        private bool IsPerfectionistAchievement(AchievementData achievement) => 
            achievement.AchievementId.ToLower().Contains("perfect") || 
            achievement.AchievementId.ToLower().Contains("100") || 
            achievement.AchievementId.ToLower().Contains("platinum");
            
        private bool IsTrialErrorGame(string bundleId) => 
            bundleId.ToLower().Contains("action") || 
            bundleId.ToLower().Contains("platform") || 
            bundleId.ToLower().Contains("arcade");
            
        private bool IsSystematicGame(string bundleId) => 
            bundleId.ToLower().Contains("management") || 
            bundleId.ToLower().Contains("tycoon") || 
            bundleId.ToLower().Contains("builder");
        
        #endregion
    }
    
    public class AcademicPredictions
    {
        public float STEMAptitude { get; set; }
        public float CreativePotential { get; set; }
        public float SocialSkills { get; set; }
        public float ExecutiveFunction { get; set; }
        public float AttentionSpan { get; set; }
        public string ProblemSolvingStyle { get; set; }
    }
    
    #endregion
}