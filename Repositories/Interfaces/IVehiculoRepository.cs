using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Repositories.Interfaces;

public interface IVehiculoRepository
{
    Task<Vehiculo?> ObtenerPorIdAsync(int id);
    Task<ResultadoPaginaDto<Vehiculo>> ObtenerAsync(
        int pagina,
        int limite,
        string? placa = null
    );
    Task<bool> ExistePlacaAsync(string placa);
    Task AgregarAsync(Vehiculo vehiculo);
}