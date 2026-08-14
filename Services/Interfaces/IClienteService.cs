using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Services.Interfaces;

public interface IClienteService
{
    Task<ResultadoPaginaDto<Cliente>> ObtenerClientesAsync(
        int pagina,
        int limite,
        string? nombre = null,
        string? identificacion = null
    );
    Task<Cliente?> ObtenerPorIdAsync(int id);
}