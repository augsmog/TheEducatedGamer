using Microsoft.AspNetCore.Mvc;
using PlatformAnalytics.GameCenter;
using System.Text.Json;

namespace TheEducatedGamer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly GameCenterAnalyticsEngine _engine;
        private readonly AnalyticsDbContext _dbContext;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(
            GameCenterAnalyticsEngine engine,
            AnalyticsDbContext dbContext,
            ILogger<AnalyticsController> logger)
        {
            _engine = engine;
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { message = "API is working!", timestamp = DateTime.UtcNow });
        }

        [HttpPost("platforms/{platform}/authenticate")]
        public async Task<IActionResult> AuthenticatePlatform(string platform)
        {
            try
            {
                _logger.LogInformation($"Authenticating {platform}");
                
                // For demo purposes, simulate authentication
                var playerId = _engine.AnonymousPlayerId;
                
                // Check if player profile exists
                var existingProfile = _dbContext.PlayerProfiles
                    .FirstOrDefault(p => p.AnonymousId == playerId);
                    
                if (existingProfile == null)
                {
                    // Create new profile
                    var profile = new PlayerProfile
                    {
                        AnonymousId = playerId
                    };
                    _dbContext.PlayerProfiles.Add(profile);
                    await _dbContext.SaveChangesAsync();
                }
                
                return Ok(new { success = true, playerId = playerId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication error");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpGet("insights/{playerId}")]
        public async Task<IActionResult> GetInsights(string playerId)
        {
            try
            {
                // For demo, return mock insights
                var mockInsights = new
                {
                    playerId = playerId,
                    dominantStyle = "Visual-Spatial",
                    confidenceScore = 0.85,
                    insights = new[]
                    {
                        "Strong visual-spatial learner",
                        "Shows high persistence in challenging content",
                        "Benefits from collaborative learning"
                    },
                    generatedAt = DateTime.UtcNow
                };
                
                return Ok(mockInsights);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting insights");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }
}