using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Services.Interfaces;

public interface IVehiculoService
{
    Task<ResultadoPaginaDto<Vehiculo>> ObtenerVehiculos(
        int pagina,
        int limite,
        string? placa = null
    );
    Task<Vehiculo?> ObtenerPorIdAsync(int id);
    Task<bool> ExistePlacaAsync(string placa);
    Task<Vehiculo> Agregar(Vehiculo vehiculo);
}