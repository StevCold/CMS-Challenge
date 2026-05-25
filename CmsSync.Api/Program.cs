using CmsSync.Core.Interfaces;
using CmsSync.Infrastructure.Auth;
using CmsSync.Infrastructure.Data;
using CmsSync.Infrastructure.Repositories;
using CmsSync.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────
// 1. Logging (structured console for observability)
// ─────────────────────────────────────────────────────────────
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// ─────────────────────────────────────────────────────────────
// 2. Database Contexts (read/write split)
// ─────────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=cms-sync.db";

// Writer context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Reader context (no-tracking by default via constructor)
builder.Services.AddDbContext<ReadOnlyAppDbContext>(options =>
    options.UseSqlite(connectionString));

// ─────────────────────────────────────────────────────────────
// 3. Authentication (two independent Basic Auth schemes)
// ─────────────────────────────────────────────────────────────
builder.Services
    .AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, CmsBasicAuthenticationHandler>(
        BasicAuthDefaults.CmsScheme, _ => { })
    .AddScheme<AuthenticationSchemeOptions, UserBasicAuthenticationHandler>(
        BasicAuthDefaults.UserScheme, _ => { });

builder.Services.AddAuthorization();

// ─────────────────────────────────────────────────────────────
// 4. Application services
// ─────────────────────────────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();
builder.Services.AddScoped<IEntityRepository, EntityRepository>();
builder.Services.AddScoped<IEventProcessor, EventProcessor>();

// ─────────────────────────────────────────────────────────────
// 5. MVC / Swagger
// ─────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ─────────────────────────────────────────────────────────────
// 6. Middleware pipeline
// ─────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ─────────────────────────────────────────────────────────────
// 7. Ensure database is created (lightweight migration for demo)
// ─────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var writeContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    writeContext.Database.EnsureCreated();
}

app.Run();

// Expose Program for WebApplicationFactory integration tests.
public partial class Program { }
