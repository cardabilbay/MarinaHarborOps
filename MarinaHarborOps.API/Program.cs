using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.API.Middleware;
using MarinaHarborOps.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Service Registration
// ============================================

// Controllers
builder.Services.AddControllers();

// Database & Identity
builder.Services.AddIdentityConfiguration(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Repositories & Services
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();

// Rate Limiting
builder.Services.AddRateLimitingConfiguration();

// Health Checks
builder.Services.AddHealthChecksConfiguration(
    builder.Configuration.GetConnectionString("DefaultConnection")!);

// Swagger/OpenAPI Documentation
builder.Services.AddSwaggerDocumentation();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ============================================
// Middleware Pipeline
// ============================================

// Swagger (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

// HTTPS Redirection
app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAll");

// Rate Limiting
app.UseRateLimiter();

// Error Handling
app.UseErrorHandling();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Health Check Endpoints
app.MapHealthChecksEndpoints();

// Controllers
app.MapControllers();

// ============================================
// Database Initialization
// ============================================

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MarinaHarborOpsDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();

