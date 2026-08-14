using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Configurations;

public class CoberturaConfiguration : IEntityTypeConfiguration<Cobertura>
{
    public void Configure(EntityTypeBuilder<Cobertura> entity)
    {
        entity.ToTable("Coberturas");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(c => c.MontoCobertura)
            .HasPrecision(18, 2);
    }
}