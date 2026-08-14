using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Data.Seed;
using sistema_de_polizas_auto.Models;
using System.Reflection;

namespace sistema_de_polizas_auto.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<Cobertura> Coberturas => Set<Cobertura>();
    public DbSet<Poliza> Polizas => Set<Poliza>();
    public DbSet<PolizaCobertura> PolizasCoberturas => Set<PolizaCobertura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());

        DataSeeder.Seed(modelBuilder);
    }
}