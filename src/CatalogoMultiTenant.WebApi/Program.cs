using CatalogoMultiTenant.Application;
using CatalogoMultiTenant.Infrastructure;
using CatalogoMultiTenant.Infrastructure.Middleware;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "FrontendCorsPolicy";

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();
builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

app.UseRouting();                              // populates route values before middleware reads them
app.UseCors(FrontendCorsPolicy);              // must run before authentication/authorization
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantSlugMiddleware>();     // runs after auth (JWT already parsed); reads {slug} from route values

app.MapControllers();

// Apply pending EF Core migrations on startup, then seed (ADR-002). Migrations
// first: the seeder populates tables the migrations create. Fail-fast: if the
// migration fails, log it and do NOT start with a half-applied schema.
try
{
    await app.Services.MigrateDatabaseAsync();
}
catch (Exception ex)
{
    app.Services.GetRequiredService<ILogger<Program>>()
        .LogCritical(ex, "Database migration failed on startup. Aborting.");
    throw;
}

// Essential tenant seeds in all environments; demo data (Nova) only in Development.
await app.Services.SeedDataAsync(includeDemoData: app.Environment.IsDevelopment());

app.Run();
