using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Data.Seed;

public static class ClienteSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente
            {
                Id = 1,
                Nombre = "Carlos Alberto Martínez López",
                Identificacion = "001-150390-0001A",
                Correo = "carlos.martinez@gmail.com"
            },
            new Cliente
            {
                Id = 2,
                Nombre = "María José Rodríguez García",
                Identificacion = "001-220685-0002B",
                Correo = "maria.rodriguez@yahoo.com"
            },
            new Cliente
            {
                Id = 3,
                Nombre = "José Antonio Pérez Hernández",
                Identificacion = "001-100178-0003C",
                Correo = "jose.perez@hotmail.com"
            },
            new Cliente
            {
                Id = 4,
                Nombre = "Ana Lucía González Torres",
                Identificacion = "001-050492-0004D",
                Correo = "ana.gonzalez@gmail.com"
            },
            new Cliente
            {
                Id = 5,
                Nombre = "Luis Fernando Castillo Morales",
                Identificacion = "001-180287-0005E",
                Correo = "luis.castillo@hotmail.com"
            },
            new Cliente
            {
                Id = 6,
                Nombre = "Daniela Sofía Ramírez Cruz",
                Identificacion = "001-270794-0006F",
                Correo = "daniela.ramirez@gmail.com"
            },
            new Cliente
            {
                Id = 7,
                Nombre = "Roberto Carlos Mendoza Silva",
                Identificacion = "001-031182-0007G",
                Correo = "roberto.mendoza@yahoo.com"
            },
            new Cliente
            {
                Id = 8,
                Nombre = "Valeria Isabel Navarro Ruiz",
                Identificacion = "001-120896-0008H",
                Correo = "valeria.navarro@hotmail.com"
            },
            new Cliente
            {
                Id = 9,
                Nombre = "Jorge Luis Espinoza Duarte",
                Identificacion = "001-250389-0009I",
                Correo = "jorge.espinoza@gmail.com"
            },
            new Cliente
            {
                Id = 10,
                Nombre = "Carolina Beatriz Flores Vargas",
                Identificacion = "001-091091-0010J",
                Correo = "carolina.flores@yahoo.com"
            }
        );
    }
}