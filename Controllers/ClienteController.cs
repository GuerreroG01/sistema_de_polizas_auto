using Microsoft.AspNetCore.Mvc;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerClientes(
        [FromQuery] int pagina = 1,
        [FromQuery] int limite = 10,
        [FromQuery] string? nombre = null,
        [FromQuery] string? identificacion = null)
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

        var resultado = await _clienteService.ObtenerClientesAsync(
            pagina,
            limite,
            nombre,
            identificacion);

        return Ok(resultado);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                mensaje = "El Id del cliente debe ser mayor que cero."
            });
        }

        var cliente = await _clienteService.ObtenerPorIdAsync(id);

        if (cliente is null)
        {
            return NotFound(new
            {
                mensaje = $"No se encontró el cliente con Id {id}."
            });
        }

        return Ok(cliente);
    }
}