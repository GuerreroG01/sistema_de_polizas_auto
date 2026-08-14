using Microsoft.AspNetCore.Mvc;
using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Dtos.Polizas;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolizasController : ControllerBase
{
    private readonly IPolizaService _polizaService;

    public PolizasController(IPolizaService polizaService)
    {
        _polizaService = polizaService;
    }

    [HttpPost("emitir")]
    public async Task<ActionResult<ResponseDto>> Emitir(
        [FromBody] EmitirRequestDto request)
    {
        try
        {
            var response = await _polizaService.EmitirAsync(request);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = response.Id },
                response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensaje = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DetalleResponseDto>> ObtenerPorId(
        int id)
    {
        var response = await _polizaService.ObtenerPorIdAsync(id);

        if (response == null)
        {
            return NotFound(
                new
                {
                    mensaje = "La póliza no existe."
                });
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginaDto<ResponseDto>>> Obtener(
        [FromQuery] int pagina = 1,
        [FromQuery] int limite = 10)
    {
        var response = await _polizaService
            .ObtenerAsync(pagina, limite);

        return Ok(response);
    }
}