using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Dtos.Common;

namespace sistema_de_polizas_auto.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<ResultadoPaginaDto<Cliente>> ObtenerAsync(
        int pagina,
        int limite,
        string? nombre = null,
        string? identificacion = null
    );
    Task<Cliente?> ObtenerPorIdAsync(int id);
}