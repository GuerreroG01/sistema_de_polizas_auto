using Microsoft.AspNetCore.Mvc;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiculosController : ControllerBase
{
    private readonly IVehiculoService _vehiculoService;

    public VehiculosController(IVehiculoService vehiculoService)
    {
        _vehiculoService = vehiculoService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerVehiculos(
        [FromQuery] int pagina = 1,
        [FromQuery] int limite = 10,
        [FromQuery] string? placa = null)
    {
        if (pagina < 1)
        {
            return BadRequest("La página debe ser mayor o igual a 1.");
        }

        if (limite < 1)
        {
            return BadRequest("El límite debe ser mayor o igual a 1.");
        }

        var resultado = await _vehiculoService.ObtenerVehiculos(
            pagina,
            limite,
            placa);

        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        if (id <= 0)
        {
            return BadRequest("El ID del vehículo debe ser mayor que 0.");
        }

        var vehiculo = await _vehiculoService.ObtenerPorIdAsync(id);

        if (vehiculo == null)
        {
            return NotFound("Vehículo no encontrado.");
        }

        return Ok(vehiculo);
    }
}