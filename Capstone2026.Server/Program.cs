using Azure.Storage.Blobs;
using Azure.Identity;
using Microsoft.Azure.PostgreSQL.Auth;
using Npgsql;
using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Capstone2026.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

string? connectionString;

if (builder.Environment.IsDevelopment())
{
    // Local development database
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
}
else
{
    //Azure PostgreSQL database
    connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The database connection string is not configured.");
}

var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);

var useEntraAuthentication = builder.Configuration.GetValue<bool>("PostgreSql:UseEntraAuthentication");

if (useEntraAuthentication)
{
    var credential = new DefaultAzureCredential();

    dataSourceBuilder.UseEntraAuthentication(credential);
}

var dataSource = dataSourceBuilder.Build();

builder.Services.AddSingleton(dataSource);

// Register Gmail SMTP email service
builder.Services.AddScoped<IEmailService, GmailEmailService>();

// Register snapshot service
builder.Services.AddScoped<SprintSnapshotService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(dataSource));

// Add services to the container.
builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;

    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Configure identity reset token expiration for password reset emails
builder.Services.Configure<DataProtectionTokenProviderOptions>(
    options =>
    {
        options.TokenLifespan = TimeSpan.FromHours(1);
    });

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return System.Threading.Tasks.Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return System.Threading.Tasks.Task.CompletedTask;
    };
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var frontendUrl = builder.Configuration["FrontendUrl"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueClient", policy =>
    {
        var origins = new List<string> 
        { 
            "http://localhost:3000",
            "http://localhost:5173",
            "http://localhost:4173",
            "https://victorious-field-0c4c0c810.2.azurestaticapps.net"
        };

        if (!string.IsNullOrWhiteSpace(frontendUrl) && !origins.Contains(frontendUrl))
        {
            origins.Add(frontendUrl);
        }

        policy
            .WithOrigins(origins.ToArray())
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Azure Blob Storage
var blobServiceUri = builder.Configuration["Storage:Azure:ServiceUri"];

if (string.IsNullOrWhiteSpace(blobServiceUri))
{
    throw new InvalidOperationException("Azure Blob Storage ServiceUri is not configured.");
}

builder.Services.AddSingleton(sp => 
    new BlobServiceClient(
        new Uri(blobServiceUri), 
        new DefaultAzureCredential()));

// Register Azure as the file storage implementation
builder.Services.AddSingleton<IFileStorage, AzureBlobFileStorage>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // General protection appliet to every request.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var partitionKey = !string.IsNullOrEmpty(userId) ? $"user:{userId}" : $"ip:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 300,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });

    // Stricter protection for authentication endpoints.
    options.AddPolicy("Login", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });

    // Separate protection for attachments uploads.
    options.AddPolicy("FileUpload", context =>
    {
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var partitionKey = !string.IsNullOrEmpty(userId) ? $"user:{userId}" : $"ip:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});

var app = builder.Build();

app.UseRouting();

app.UseCors("VueClient");

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
