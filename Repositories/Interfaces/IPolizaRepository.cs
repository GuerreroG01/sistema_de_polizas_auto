using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Dtos.Common;

public interface IPolizaRepository
{
    Task<ResultadoPaginaDto<Poliza>> ObtenerAsync( int pagina, int limite );
    Task<Poliza?> ObtenerPorIdAsync(int id);
    Task<Poliza> CrearAsync(Poliza poliza);
    Task<Poliza> ActualizarAsync(Poliza poliza);
}