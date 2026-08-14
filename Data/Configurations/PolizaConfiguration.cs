using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Configurations;

public class PolizaConfiguration : IEntityTypeConfiguration<Poliza>
{
    public void Configure(EntityTypeBuilder<Poliza> entity)
    {
        entity.ToTable("Polizas");

        entity.HasKey(p => p.Id);

        entity.Property(p => p.NumeroPoliza)
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);

        entity.Property(p => p.SumaAsegurada)
            .HasPrecision(18, 2);

        entity.Property(p => p.PrimaTotal)
            .HasPrecision(18, 2);

        entity.Property(p => p.FechaEmision)
            .IsRequired();
            
        entity.HasIndex(p => p.NumeroPoliza)
            .IsUnique();

        entity.HasIndex(p => p.ClienteId);

        entity.HasIndex(p => p.VehiculoId);

        entity.HasOne(p => p.Cliente)
            .WithMany(c => c.Polizas)
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.Vehiculo)
            .WithMany(v => v.Polizas)
            .HasForeignKey(p => p.VehiculoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}