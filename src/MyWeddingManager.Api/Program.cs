using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Application;
using MyWeddingManager.Infrastructure;
using MyWeddingManager.Infrastructure.Interfaces;
using MyWeddingManager.Infrastructure.Repositories;
using System.Reflection;
using MyWeddingManager.Application.Wedding;
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers();

// --- Database ---
builder.Services.AddDbContext<MyWeddingManagerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// --- Repositories & Handlers ---
builder.Services.AddScoped<IWeddingRepository, WeddingRepository>();
builder.Services.AddScoped<WeddingProcessor>();
builder.Services.AddScoped<GetWeddingByIdHandler>();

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
