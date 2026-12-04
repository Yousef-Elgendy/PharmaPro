using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PharmaPro.API.Middleware;
using PharmaPro.Core.Interfaces;
using PharmaPro.Core.Settings;
using PharmaPro.Infrastructure.Data;
using PharmaPro.Infrastructure.Data.Seed;
using PharmaPro.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ─── Database ─────────────────────────────────────────────────────────────────
var dbProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(
            builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=pharmacy.db",
            b => b.MigrationsAssembly("PharmaPro.Infrastructure"));
    else
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            b => b.MigrationsAssembly("PharmaPro.Infrastructure"));
});

// ─── JWT Settings (single resolved instance used by BOTH validator and AuthService) ──
// Resolution order:
//   1. dotnet user-secrets   → "JwtSettings:SecretKey"
//   2. Environment variable  → PHARMAPRO_JWT__SECRETKEY (double underscore)
//   3. appsettings.json      → placeholder (triggers dev fallback below)
//
// Set in development:
//   cd src/PharmaPro.API
//   dotnet user-secrets init
//   dotnet user-secrets set "JwtSettings:SecretKey" "YourLongSecretAtLeast32Chars!"
//
// Set in production:
//   export PHARMAPRO_JWT__SECRETKEY="YourLongSecretAtLeast32Chars!"
var jwtConfig = builder.Configuration.GetSection("JwtSettings");
var jwtSettings = jwtConfig.Get<JwtSettings>() ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) || jwtSettings.SecretKey.StartsWith("PLACEHOLDER"))
{
    jwtSettings.SecretKey = "DevOnly_LocalTestingKey_MustBeAtLeast32Chars!";
    Console.WriteLine("[WARNING] JwtSettings:SecretKey is using a dev fallback. " +
                      "Set it via User Secrets or the PHARMAPRO_JWT__SECRETKEY env var.");
}

// Register as a singleton so IOptions<JwtSettings> works in AuthService
builder.Services.AddSingleton(Options.Create(jwtSettings));

// ─── JWT Authentication ───────────────────────────────────────────────────────
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey         = signingKey,   // ← same key object used in AuthService
            ValidateIssuer           = true,
            ValidIssuer              = jwtSettings.Issuer,
            ValidateAudience         = true,
            ValidAudience            = jwtSettings.Audience,
            ValidateLifetime         = true,
            ClockSkew                = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// ─── Application Services ─────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IStockInService, StockInService>();
builder.Services.AddScoped<IBatchService, BatchService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// ─── CORS ─────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// ─── Controllers ─────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

// ─── Swagger / OpenAPI ───────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Pharmacy Management System API",
        Version     = "v1",
        Description = "DEPI Graduation Project — Pharmacy Sales & Inventory"
    });

    // Define Bearer scheme once — Swagger UI shows the Authorize button
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Paste your JWT token here (without the 'Bearer ' prefix — Swagger adds it)."
    });

    // Apply globally so every endpoint shows the lock icon
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var app = builder.Build();

// ─── Seed data on startup ─────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(db);
}

// ─── Middleware pipeline ──────────────────────────────────────────────────────
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Pharmacy API v1");
    c.RoutePrefix = "swagger";
    c.DisplayRequestDuration();
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
