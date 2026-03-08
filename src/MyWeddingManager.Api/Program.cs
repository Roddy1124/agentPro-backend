using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Infrastructure;
using MyWeddingManager.Infrastructure.Interfaces;
using MyWeddingManager.Infrastructure.Repositories;
using src.MyWeddingManager.Application.Wedding;
using src.MyWeddingManager.Application.Wedding.Queries.GetWedding;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers(); // ← OBLIGATOIRE pour MapControllers()

builder.Services.AddDbContext<MyWeddingManagerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IWeddingRepository, WeddingRepository>();
builder.Services.AddScoped<GetWeddingByIdHandler>();
builder.Services.AddScoped<WeddingProcessor>();

var app = builder.Build();

// --- Pipeline ---
app.MapControllers();

app.Run();
