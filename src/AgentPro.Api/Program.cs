using System.Text.Json.Serialization;
using AgentPro_backend.FootballApiService;
using AgentPro_backend.FootballApiService.Interfaces;
using Microsoft.EntityFrameworkCore;
using AgentPro.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

// --- Database ---
builder.Services.AddDbContext<AgentProDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// --- AutoMapper ---
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
});

// --- CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddHttpClient<
    IFootballApiService,
    FootballApiService>(client =>
{
    client.BaseAddress =
        new Uri("https://v3.football.api-sports.io/");

    client.DefaultRequestHeaders.Add(
        "x-apisports-key",
        builder.Configuration["FootballApi:ApiKey"]
    );
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- Middleware ---
app.UseCors("AllowFrontend");

app.MapControllers();

app.Run();
