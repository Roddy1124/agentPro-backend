using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Mapper;
using MyWeddingManager.Infrastructure;
using MyWeddingManager.Infrastructure.Interfaces;
using MyWeddingManager.Infrastructure.Repositories;
using src.MyWeddingManager.Application.Wedding;
using src.MyWeddingManager.Application.Wedding.Queries.GetWedding;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers();

builder.Services.AddDbContext<MyWeddingManagerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IWeddingRepository, WeddingRepository>();
builder.Services.AddScoped<GetWeddingByIdHandler>();
builder.Services.AddScoped<WeddingProcessor>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ExpenseMapper>());

var app = builder.Build();

// --- Pipeline ---
app.MapControllers();

app.Run();
