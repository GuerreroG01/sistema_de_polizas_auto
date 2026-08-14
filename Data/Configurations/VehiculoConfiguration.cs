using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Configurations;

public class VehiculoConfiguration : IEntityTypeConfiguration<Vehiculo>
{
    public void Configure(EntityTypeBuilder<Vehiculo> entity)
    {
        entity.ToTable("Vehiculos");

        entity.HasKey(v => v.Id);

        entity.Property(v => v.Placa)
            .IsRequired()
            .HasMaxLength(20);

        entity.Property(v => v.Marca)
            .IsRequired()
            .HasMaxLength(50);

        entity.Property(v => v.Modelo)
            .IsRequired()
            .HasMaxLength(50);

        entity.Property(v => v.ValorComercial)
            .HasPrecision(18, 2);

        entity.HasIndex(v => v.Placa)
            .IsUnique();
    }
}