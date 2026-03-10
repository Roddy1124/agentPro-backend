using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Application;
using MyWeddingManager.Infrastructure;
using MyWeddingManager.Infrastructure.Interfaces;
using MyWeddingManager.Infrastructure.Repositories;
using src.MyWeddingManager.Application.Wedding.Queries.GetWedding;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers();

builder.Services.AddDbContext<MyWeddingManagerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IWeddingRepository, WeddingRepository>();
builder.Services.AddScoped<WeddingProcessor>();
builder.Services.AddScoped<GetWeddingByIdHandler>();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
});

var app = builder.Build();

app.MapControllers();

app.Run();
