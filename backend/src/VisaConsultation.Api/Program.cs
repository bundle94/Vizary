using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using VisaConsultation.Api.Middleware;
using VisaConsultation.Application;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Infrastructure;
using VisaConsultation.Infrastructure.Auth;
using VisaConsultation.Infrastructure.Persistence;
using VisaConsultation.Infrastructure.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Render's managed Postgres exposes a "postgres://user:pass@host:port/db" URI via DATABASE_URL rather
// than the Npgsql keyword=value format appsettings.json uses locally — translate it when present.
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (!string.IsNullOrEmpty(databaseUrl))
{
    // System.Uri doesn't recognize "postgres"/"postgresql" as a scheme with a port, so uri.Port comes
    // back -1 even when one is present — swap in a scheme it does know purely for parsing. Render's
    // internal DATABASE_URL also omits the port entirely, which then reads back as http's default
    // port (80) rather than -1 — IsDefaultPort catches that case so we fall back to Postgres's port.
    var parseableUrl = databaseUrl.Replace("postgres://", "http://").Replace("postgresql://", "http://");
    var uri = new Uri(parseableUrl);
    var userInfo = uri.UserInfo.Split(':', 2);
    var port = uri.IsDefaultPort ? 5432 : uri.Port;
    builder.Configuration["ConnectionStrings:Default"] =
        $"Host={uri.Host};Port={port};Database={uri.AbsolutePath.TrimStart('/')};" +
        $"Username={userInfo[0]};Password={userInfo[1]};SSL Mode=Require;Trust Server Certificate=true";
}

// Shared between the api and scoring-service via a Render env var group under one flat key, rather
// than the nested ScoringService__SharedSecret name this config binds to elsewhere.
var scoringSharedSecret = Environment.GetEnvironmentVariable("SCORING_SHARED_SECRET");
if (!string.IsNullOrEmpty(scoringSharedSecret))
{
    builder.Configuration["ScoringService:SharedSecret"] = scoringSharedSecret;
}

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Vizary Global API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey))
    };
});

builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    await DbSeeder.SeedAsync(db, passwordHasher, builder.Configuration);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok("healthy")).AllowAnonymous();

app.MapControllers();

app.Run();
