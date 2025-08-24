using Microsoft.EntityFrameworkCore;
using PlatformAnalytics.GameCenter;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add SQLite database
builder.Services.AddDbContext<AnalyticsDbContext>(options =>
    options.UseSqlite("Data Source=educated_gamer.db"));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .WithOrigins("http://localhost:3000", "http://localhost:3001") // Specific origins
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()); // Add this for cookies/auth
});

// Register services
builder.Services.AddScoped<GameCenterAnalyticsEngine>(sp => 
{
    var config = new GameCenterAnalyticsEngine.EngineConfig
    {
        RequireParentalConsent = false,
        AnonymizeData = true
    };
    return new GameCenterAnalyticsEngine(config);
});

builder.Services.AddScoped<GameEducationalAssessmentEngine>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AnalyticsDbContext>();
    dbContext.Database.EnsureCreated();
}

Console.WriteLine("API is starting...");
Console.WriteLine($"Swagger UI available at: http://localhost:5XXX/swagger");

app.Run();