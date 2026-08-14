using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Data;
using sistema_de_polizas_auto.Repositories;
using sistema_de_polizas_auto.Repositories.Interfaces;
using sistema_de_polizas_auto.Services;
using sistema_de_polizas_auto.Services.Interfaces;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var dbHost = builder.Configuration["DB_HOST"]
    ?? throw new InvalidOperationException("DB_HOST no configurado.");

var dbName = builder.Configuration["DB_NAME"]
    ?? throw new InvalidOperationException("DB_NAME no configurado.");

var dbUser = builder.Configuration["DB_USER"]
    ?? throw new InvalidOperationException("DB_USER no configurado.");

var dbPassword = builder.Configuration["DB_PASSWORD"]
    ?? throw new InvalidOperationException("DB_PASSWORD no configurado.");

var dbPort = builder.Configuration["DB_PORT"] ?? "1433";

var connectionString =
    $"Server={dbHost},{dbPort};" +
    $"Database={dbName};" +
    $"User Id={dbUser};" +
    $"Password={dbPassword};" +
    "TrustServerCertificate=True;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ICoberturaRepository, CoberturaRepository>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IPolizaRepository, PolizaRepository>();

builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ICoberturaService, CoberturaService>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();
builder.Services.AddScoped<IPolizaService, PolizaService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();