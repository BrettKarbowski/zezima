using Azure.Storage.Blobs;
using Azure.Identity;
using Microsoft.Azure.PostgreSQL.Auth;
using Npgsql;
using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Capstone2026.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseNpgsql(
//        builder.Configuration.GetConnectionString("DefaultConnection")));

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

var app = builder.Build();

app.UseCors("VueClient");

//app.UseDefaultFiles();
//app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//app.MapFallbackToFile("/index.html");

app.Run();
