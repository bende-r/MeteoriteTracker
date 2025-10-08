using MeteoriteTracker.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MeteoriteDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("MeteoritesDb"));
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Run();