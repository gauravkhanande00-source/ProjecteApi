using Microsoft.EntityFrameworkCore;
using ProjecteApi.Models;

var builder = WebApplication.CreateBuilder(args);

// १. CORS पॉलिसी ॲड करा
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add services to the container.
builder.Services.AddControllers();

// Database Connection
builder.Services.AddDbContext<CompanyDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// २. Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ३. CORS पॉलिसी इथे वापरा (Routing च्या आधी)
app.UseCors("AllowAll");

app.UseRouting(); // Routing इनेबल करा

app.UseAuthorization();

app.MapControllers();

app.Run();