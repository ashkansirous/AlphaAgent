using System.Text.Json.Serialization;
using AlphaAgent.Api.Application;
using AlphaAgent.Api.Auth;
using AlphaAgent.Api.Common;
using AlphaAgent.Api.Constants;
using AlphaAgent.Api.Endpoints;
using AlphaAgent.Infrastructure;
using AlphaAgent.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var connectionString = builder.Configuration.GetConnectionString(PersistenceConstants.ConnectionStringName) ?? string.Empty;
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplication();
builder.Services.AddAppAuthentication(builder.Configuration);
builder.Services.AddSpaCors(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Apply migrations only when a real database is configured; integration tests
// swap in the in-memory provider and skip this.
if (!string.IsNullOrWhiteSpace(connectionString))
{
    await app.Services.ApplyMigrationsAsync();
}

app.UseCors(CorsConstants.SpaPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthEndpoints();
app.MapAuthEndpoints();
app.MapPortfolioEndpoints();

app.Run();

// Exposed so WebApplicationFactory<Program> can boot the app in tests.
public partial class Program;
