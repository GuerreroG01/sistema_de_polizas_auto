using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Dtos.Common;

namespace sistema_de_polizas_auto.Repositories.Interfaces;

public interface ICoberturaRepository
{
    Task<ResultadoPaginaDto<Cobertura>> ObtenerAsync(
        int pagina,
        int limite,
        string? nombre = null
    );
    Task<(List<Cobertura> Coberturas, List<int> IdsNoEncontrados)> ObtenerPorIdsAsync (IEnumerable<int> ids);
}