using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Services;

public class CoberturaService : ICoberturaService
{
    private readonly ICoberturaRepository _coberturaRepository;

    public CoberturaService(ICoberturaRepository coberturaRepository)
    {
        _coberturaRepository = coberturaRepository;
    }

    public async Task<ResultadoPaginaDto<Cobertura>> ObtenerCoberturasAsync(
        int pagina,
        int limite,
        string? nombre = null)
    {
        return await _coberturaRepository.ObtenerAsync(
            pagina,
            limite,
            nombre);
    }

    public async Task<(List<Cobertura> Coberturas,List<int> IdsNoEncontrados)> 
        ObtenerPorIdsAsync(IEnumerable<int> ids)
    {
        return await _coberturaRepository.ObtenerPorIdsAsync(ids);
    }
}