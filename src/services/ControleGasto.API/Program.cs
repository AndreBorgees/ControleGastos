using ControleGasto.API.Configuration;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOpenApiConfiguration()
    .AddApiConfiguration(builder.Configuration);

builder.Services.RegisterServices();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

var app = builder.Build();

app.UseOpenApiConfiguration();
app.UseApiConfiguration();

app.Run();
