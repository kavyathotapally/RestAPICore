
using Common.Extensions;
using OTARestAPI.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Common configurations
builder.Services.AddCommonServices(builder.Configuration);
builder.Host.UseSerilog();


// API-specific service registrations go here
builder.Services.AddScoped<OTAAuthService>();
builder.Services.AddScoped<OTACityService>();

var app = builder.Build();

// Common middleware
app.UseCommonMiddleware();

app.Run();