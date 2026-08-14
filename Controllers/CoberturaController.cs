using Microsoft.AspNetCore.Mvc;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoberturasController : ControllerBase
{
    private readonly ICoberturaService _coberturaService;

    public CoberturasController(ICoberturaService coberturaService)
    {
        _coberturaService = coberturaService;
    }

    [HttpGet]
    public async Task<IActionResult> Obtener(
        [FromQuery] int pagina = 1,
        [FromQuery] int limite = 10,
        [FromQuery] string? nombre = null)
    {
        if (pagina < 1)
        {
            return BadRequest(new
            {
                mensaje = "La página debe ser mayor o igual a 1."
            });
        }

        if (limite < 1 || limite > 100)
        {
            return BadRequest(new
            {
                mensaje = "El límite debe estar entre 1 y 100."
            });
        }

        var resultado = await _coberturaService.ObtenerCoberturasAsync(
            pagina,
            limite,
            nombre
        );

        return Ok(resultado);
    }
}