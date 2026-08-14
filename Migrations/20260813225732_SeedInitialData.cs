using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace sistema_de_polizas_auto.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Correo", "Identificacion", "Nombre" },
                values: new object[,]
                {
                    { 1, "carlos.martinez@gmail.com", "001-150390-0001A", "Carlos Alberto Martínez López" },
                    { 2, "maria.rodriguez@yahoo.com", "001-220685-0002B", "María José Rodríguez García" },
                    { 3, "jose.perez@hotmail.com", "001-100178-0003C", "José Antonio Pérez Hernández" },
                    { 4, "ana.gonzalez@gmail.com", "001-050492-0004D", "Ana Lucía González Torres" },
                    { 5, "luis.castillo@hotmail.com", "001-180287-0005E", "Luis Fernando Castillo Morales" },
                    { 6, "daniela.ramirez@gmail.com", "001-270794-0006F", "Daniela Sofía Ramírez Cruz" },
                    { 7, "roberto.mendoza@yahoo.com", "001-031182-0007G", "Roberto Carlos Mendoza Silva" },
                    { 8, "valeria.navarro@hotmail.com", "001-120896-0008H", "Valeria Isabel Navarro Ruiz" },
                    { 9, "jorge.espinoza@gmail.com", "001-250389-0009I", "Jorge Luis Espinoza Duarte" },
                    { 10, "carolina.flores@yahoo.com", "001-091091-0010J", "Carolina Beatriz Flores Vargas" }
                });

            migrationBuilder.InsertData(
                table: "Coberturas",
                columns: new[] { "Id", "MontoCobertura", "Nombre" },
                values: new object[,]
                {
                    { 1, 500.00m, "Robo" },
                    { 2, 750.00m, "Choque" },
                    { 3, 1000.00m, "Responsabilidad Civil" },
                    { 4, 600.00m, "Daños a Terceros" },
                    { 5, 1500.00m, "Incendio" },
                    { 6, 1200.00m, "Daños por Fenómenos Naturales" },
                    { 7, 800.00m, "Vandalismo" },
                    { 8, 2000.00m, "Accidentes Personales" },
                    { 9, 400.00m, "Asistencia Vial" },
                    { 10, 700.00m, "Rotura de Cristales" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Coberturas",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
