using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("WebApplication4Context") ?? throw new InvalidOperationException("Connection string 'WebApplication4Context' not found.");

builder.Services.AddDbContext<WebApplication4Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("WebApplication4Context"))
    .UseLazyLoadingProxies()
    .LogTo(Console.WriteLine, LogLevel.Information));

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
    