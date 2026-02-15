using AutoMapper;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Application.Interfaces.SignalR;
using HireQuestVR.Application.Mappings;
using HireQuestVR.Domain.Models;
using HireQuestVR.Infrastructure.BackgroundServices;
using HireQuestVR.Infrastructure.DBContext;
using HireQuestVR.Infrastructure.Hubs;
using HireQuestVR.Infrastructure.Repositories;
using HireQuestVR.Infrastructure.Services;
using HireQuestVR.Infrastructure.Services.authorization;
using HireQuestVR.Infrastructure.Services.SignalR;
using HireQuestVR.Infrastructure.Services.Speech;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    )
);
// Add Identity
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!);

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
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        ClockSkew = TimeSpan.Zero
    };
});



// Add Services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserPreferencesService, UserPreferencesService>();
builder.Services.AddScoped<IUserPreferencesOptionsService, UserPreferencesOptionsService>();
builder.Services.AddHttpClient<IInterviewService, InterviewService>(client =>
{
    client.BaseAddress = new Uri("https://hanaa-22-hirequestai.hf.space/");
});

builder.Services.AddHttpClient<ISpeechService, SpeechService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IPresenceService, PresenceService>();
builder.Services.AddSingleton<IConnectionMappingService, ConnectionMappingService>();
builder.Services.AddScoped<IInterviewRepository, InterviewRepository>();


// Register background services
builder.Services.AddHostedService<VRStateBatchingService>();
builder.Services.AddHostedService<SessionTimeoutService>();
builder.Services.AddHostedService<PresenceCleanupService>();
builder.Services.AddHostedService<InterviewReminderService>();


builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();


// Add Automapper
builder.Services.AddAutoMapper(cfg => {
    cfg.AddMaps(typeof(UserPreferencesProfile).Assembly);
    cfg.AddProfile<AuthMappingProfile>();
});
// Configure Swagger with JWT
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HireQuestVR API",
        Version = "v1"
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAuthenticatedUser", policy =>
    {
        policy.RequireAuthenticatedUser();
    });

    options.AddPolicy("RequireCandidate", policy =>
    {
        policy.RequireRole("Candidate");
    });

    options.AddPolicy("RequireInterviewer", policy =>
    {
        policy.RequireRole("Interviewer");
    });
});

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
    options.KeepAliveInterval = TimeSpan.FromSeconds(10);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
    options.HandshakeTimeout = TimeSpan.FromSeconds(15);
    options.MaximumReceiveMessageSize = 1024 * 1024; // 1MB for VR data
    options.StreamBufferCapacity = 10;
    options.MaximumParallelInvocationsPerClient = 1;
});

builder.Services.AddMemoryCache();

var app = builder.Build();

if (app.Environment.IsDevelopment()|| app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.MapHub<SessionHub>("/hubs/session");
app.MapHub<InterviewHub>("/hubs/interview");
app.MapHub<VRStateHub>("/hubs/vrstate");
app.MapHub<FeedbackHub>("/hubs/feedback");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

// Hub info endpoint
app.MapGet("/api/hubs/info", () => Results.Ok(new
{
    hubs = new[]
    {
        new { name = "Session Hub", path = "/hubs/session" },
        new { name = "Interview Hub", path = "/hubs/interview" },
        new { name = "VR State Hub", path = "/hubs/vrstate" },
        new { name = "Feedback Hub", path = "/hubs/feedback" }
    }
}));
app.Run();
