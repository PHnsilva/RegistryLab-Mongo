using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using RegistryLab.Mongo.Api.Application.Services;
using RegistryLab.Mongo.Api.Domain.Contracts;
using RegistryLab.Mongo.Api.Domain.Entities;
using RegistryLab.Mongo.Api.Infrastructure.Persistence;
using RegistryLab.Mongo.Api.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var mongoSettings = builder.Configuration
    .GetSection("MongoDbSettings")
    .Get<MongoDbSettings>() ?? new MongoDbSettings();

builder.Services.AddSingleton(mongoSettings);
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoSettings.ConnectionString));
builder.Services.AddSingleton(serviceProvider =>
    serviceProvider.GetRequiredService<IMongoClient>().GetDatabase(mongoSettings.DatabaseName));
builder.Services.AddSingleton(serviceProvider =>
    serviceProvider.GetRequiredService<IMongoDatabase>()
        .GetCollection<Usuario>(mongoSettings.CollectionName));
builder.Services.AddSingleton<IUsuarioRepository, MongoUsuarioRepository>();
builder.Services.AddSingleton<MongoIndexInitializer>();

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var initializer = scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>();
    await initializer.CreateIndexesAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Testing"))
    app.UseHttpsRedirection();

app.MapControllers();
app.Run();

public partial class Program { }
