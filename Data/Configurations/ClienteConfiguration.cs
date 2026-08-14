using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> entity)
    {
        entity.ToTable("Clientes");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(c => c.Identificacion)
            .IsRequired()
            .HasMaxLength(30);

        entity.Property(c => c.Correo)
            .IsRequired()
            .HasMaxLength(150);

        entity.HasIndex(c => c.Identificacion)
            .IsUnique();
    }
}