using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Seed;

public static class CoberturaSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cobertura>().HasData(
            new Cobertura
            {
                Id = 1,
                Nombre = "Robo",
                MontoCobertura = 500.00m
            },
            new Cobertura
            {
                Id = 2,
                Nombre = "Choque",
                MontoCobertura = 750.00m
            },
            new Cobertura
            {
                Id = 3,
                Nombre = "Responsabilidad Civil",
                MontoCobertura = 1000.00m
            },
            new Cobertura
            {
                Id = 4,
                Nombre = "Daños a Terceros",
                MontoCobertura = 600.00m
            },
            new Cobertura
            {
                Id = 5,
                Nombre = "Incendio",
                MontoCobertura = 1500.00m
            },
            new Cobertura
            {
                Id = 6,
                Nombre = "Daños por Fenómenos Naturales",
                MontoCobertura = 1200.00m
            },
            new Cobertura
            {
                Id = 7,
                Nombre = "Vandalismo",
                MontoCobertura = 800.00m
            },
            new Cobertura
            {
                Id = 8,
                Nombre = "Accidentes Personales",
                MontoCobertura = 2000.00m
            },
            new Cobertura
            {
                Id = 9,
                Nombre = "Asistencia Vial",
                MontoCobertura = 400.00m
            },
            new Cobertura
            {
                Id = 10,
                Nombre = "Rotura de Cristales",
                MontoCobertura = 700.00m
            }
        );
    }
}