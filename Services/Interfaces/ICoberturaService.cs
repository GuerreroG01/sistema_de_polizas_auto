using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;

namespace sistema_de_polizas_auto.Services.Interfaces;

public interface ICoberturaService
{
    Task<ResultadoPaginaDto<Cobertura>> ObtenerCoberturasAsync(
        int pagina,
        int limite,
        string? nombre = null
    );
    Task<(List<Cobertura> Coberturas,List<int> IdsNoEncontrados)> ObtenerPorIdsAsync(IEnumerable<int> ids);
}