var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");
var postgres = builder.AddPostgres("postgres").WithDataVolume();

var meteorites = postgres.AddDatabase("meteorites");

var dataCollector = builder.AddProject("data-collector",
    "../MeteoriteTracker.DataCollector/MeteoriteTracker.DataCollector.csproj")
    .WithReference(cache)
    .WithReference(meteorites);

var api = builder.AddProject("api",
    "../MeteoriteTracker.Api/MeteoriteTracker.Api.csproj")
    .WithReference(cache)
    .WithReference(meteorites);

builder.Build().Run();