using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication1.Infrastructure;
using WebApplication1.Seed;
using WebApplication1.services;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

// Bind to all interfaces by default so physical Android devices on the LAN can reach
// the host. Use HatchMate:BindUrl for an explicit deployment binding; do not
// inherit a localhost-only launch profile into the mobile app's API path.
builder.WebHost.UseUrls(builder.Configuration["HatchMate:BindUrl"] ?? "http://0.0.0.0:5000");
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks().AddCheck<MongoHealthCheck>("mongodb");
builder.Services.AddOpenApiDocument(configure =>
{
    configure.Title = "HatchMate API";
    configure.Version = "v1";
});
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));
var jwtKeyString = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
if (string.IsNullOrEmpty(jwtKeyString))
{
    throw new InvalidOperationException("Configuration value 'Jwt:Key' is missing. Add a secure key of at least 32 bytes (256 bits).");
}
var jwtKeyBytes = Encoding.UTF8.GetBytes(jwtKeyString);
if (jwtKeyBytes.Length < 32)
{
    throw new InvalidOperationException($"Configuration value 'Jwt:Key' must be at least 32 bytes (256 bits). Current length: {jwtKeyBytes.Length} bytes.");
}
if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException("Configuration values 'Jwt:Issuer' and 'Jwt:Audience' are required.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes)
        };
    });
builder.Services.AddSingleton<MongoDBService>();
builder.Services.AddScoped<JWTservice>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<PetService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<SeedService>();
builder.Services.AddScoped<EmoteSeed>();
builder.Services.AddScoped<LevelSeed>();
builder.Services.AddHttpClient<GitHubService>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("HatchMate/1.0");
});
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var obj = scope.ServiceProvider.GetRequiredService<EmoteSeed>();
    var obj2 = scope.ServiceProvider.GetRequiredService<LevelSeed>();
    await obj2.LevelAsync();
    await obj.EmoteSeedAsync();
}
app.UseExceptionHandler();
app.UseOpenApi();
app.UseSwaggerUi();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers(); 

app.Run();
