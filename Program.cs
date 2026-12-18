using protien_bar_api.Data;
using Microsoft.EntityFrameworkCore;
using protien_bar_api.Repositories;
using protien_bar_api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); 

builder.Services.AddScoped<IBarsRepository, BarRepository>(); 
builder.Services.AddScoped<IBarServices, BarServices>(); 

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5168", "https://protein-bar-frontend.vercel.app")
        .AllowAnyHeader()
        .AllowAnyMethod(); 
    }); 
}); 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

 

app.MapControllers();

app.Run();
