using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Configurations;

public class PolizaCoberturaConfiguration : IEntityTypeConfiguration<PolizaCobertura>
{
    public void Configure(EntityTypeBuilder<PolizaCobertura> entity)
    {
        entity.ToTable("PolizasCoberturas");

        entity.HasKey(pc => new
        {
            pc.PolizaId,
            pc.CoberturaId
        });

        entity.HasOne(pc => pc.Poliza)
            .WithMany(p => p.PolizasCoberturas)
            .HasForeignKey(pc => pc.PolizaId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(pc => pc.Cobertura)
            .WithMany(c => c.PolizasCoberturas)
            .HasForeignKey(pc => pc.CoberturaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}