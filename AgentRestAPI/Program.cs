using AgentRestAPI.Services;
using Common.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Common configurations
builder.Services.AddCommonServices(builder.Configuration);
builder.Host.UseSerilog();


// API-specific service registrations go here
builder.Services.AddScoped<AgentAuthService>();
builder.Services.AddScoped<AgentCityService>();

var app = builder.Build();

// Common middleware
app.UseCommonMiddleware();

app.Run();