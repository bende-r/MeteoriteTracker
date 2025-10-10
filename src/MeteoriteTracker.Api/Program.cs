using FluentValidation;
using FluentValidation.AspNetCore;

using MeteoriteTracker.Api.Middleware;
using MeteoriteTracker.Application;
using MeteoriteTracker.Infrastructure.Persistence;

using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var services = builder.Services;

services.AddApplication();
services.AddInfrastructure(builder.Configuration);

services.AddExceptionHandler<GlobalExceptionHandler>();
services.AddProblemDetails();

builder.AddRedisDistributedCache(connectionName: "cache");

services.AddFluentValidationAutoValidation();
services.AddValidatorsFromAssembly(typeof(InfrastructureServiceExtensions).Assembly, ServiceLifetime.Scoped);

services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MeteoriteTracker API", Version = "v1" });
});

services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddHostedService<DatabaseInitializer>();
var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MeteoriteTracker API V1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseAuthorization();
app.MapControllers();

app.Run();