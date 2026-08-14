using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<ResultadoPaginaDto<Cliente>> ObtenerClientesAsync(
        int pagina,
        int limite,
        string? nombre = null,
        string? identificacion = null)
    {
        return await _clienteRepository.ObtenerAsync(
            pagina,
            limite,
            nombre,
            identificacion);
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _clienteRepository.ObtenerPorIdAsync(id);
    }
}