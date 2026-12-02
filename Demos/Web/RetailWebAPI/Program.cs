using Microsoft.EntityFrameworkCore;
using RetailWebAPI.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<RetailDbContext>(options =>
    options.UseInMemoryDatabase("RetailDb"));

builder.Services.AddControllers();

builder.Services.AddHealthChecks();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    var proxyIp = builder.Configuration["ReverseProxy:KnownProxy"];

    if (IPAddress.TryParse(proxyIp, out var address))
    {
        options.KnownProxies.Add(address);
    }
});


builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    var proxyIp = builder.Configuration["ReverseProxy:KnownProxy"];

    if (IPAddress.TryParse(proxyIp, out var address))
    {
        options.KnownProxies.Add(address);
    }
});


builder.Services.AddProblemDetails(); // Register standardized error messages
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("RetailFrontendPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500")
              .WithMethods(
                "GET", "POST", "PUT", "PATCH", "DELETE")
              .WithHeaders("Content-Type")
              .WithExposedHeaders("Location");
    });
});


var app = builder.Build();
app.UseExceptionHandler();
app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
//app.UseRouting();
app.UseCors("RetailFrontendPolicy");

app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapGet("/deployment-info",
    (HttpContext context,
     IWebHostEnvironment environment,
     IServer server) =>
{
    return Results.Ok(new
    {
        Application = "Retail Management System",

        DeploymentType =
            app.Configuration["DeploymentType"] ?? "Native",

        Environment = environment.EnvironmentName,

        OperatingSystem = RuntimeInformation.OSDescription,

        Framework = RuntimeInformation.FrameworkDescription,

        MachineName = Environment.MachineName,

        ProcessName = Process.GetCurrentProcess().ProcessName,

        ProcessId = Environment.ProcessId,

        RunningInContainer =
            Environment.GetEnvironmentVariable(
                "DOTNET_RUNNING_IN_CONTAINER"),

        Server = server.GetType().Name,

        Protocol = context.Request.Protocol,

        Scheme = context.Request.Scheme,

        Host = context.Request.Host.ToString(),

        LocalPort = context.Connection.LocalPort,

        Timestamp = DateTime.UtcNow
    });
});

app.MapControllers();

app.Run();
