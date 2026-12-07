using Common.Extensions;
using Serilog;
using TYRestAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Common configurations
builder.Services.AddCommonServices(builder.Configuration);
builder.Host.UseSerilog();
builder.Services.AddScoped<TYAuthService>();
builder.Services.AddScoped<TYCityService>();


// API-specific service registrations go here

var app = builder.Build();

// Common middleware
app.UseCommonMiddleware();

app.Run();