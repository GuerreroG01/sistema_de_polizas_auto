using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Dtos.Polizas;

namespace sistema_de_polizas_auto.Services.Interfaces;

public interface IPolizaService
{
    Task<ResponseDto> EmitirAsync(EmitirRequestDto request);
    Task<DetalleResponseDto?> ObtenerPorIdAsync(int id);
    Task<ResultadoPaginaDto<HistorialResponseDto>> ObtenerAsync(int pagina, int limite);
}