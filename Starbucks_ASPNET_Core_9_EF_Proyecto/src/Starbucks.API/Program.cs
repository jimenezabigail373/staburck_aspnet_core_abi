using Microsoft.EntityFrameworkCore;
using Starbucks.Application.Interfaces;
using Starbucks.Application.Services;
using Starbucks.Persistence.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var provider = builder.Configuration.GetValue("DatabaseProvider", "Sqlite");
var connectionString = builder.Configuration.GetConnectionString(provider);

builder.Services.AddDbContext<StarbucksDbContext>(options =>
{
    if (provider.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
    {
        options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
        return;
    }

    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<ICoffeeService, CoffeeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
