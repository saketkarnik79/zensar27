using Microsoft.EntityFrameworkCore;
using RetailWebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<RetailDbContext>(options =>
    options.UseInMemoryDatabase("RetailDb"));

builder.Services.AddControllers();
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
//app.UseRouting();
app.UseCors("RetailFrontendPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
