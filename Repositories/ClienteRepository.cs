using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Data;
using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;

namespace sistema_de_polizas_auto.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoPaginaDto<Cliente>> ObtenerAsync(
        int pagina,
        int limite,
        string? nombre = null,
        string? identificacion = null)
    {
        var query = _context.Clientes
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            query = query.Where(c =>
                c.Nombre.Contains(nombre));
        }

        if (!string.IsNullOrWhiteSpace(identificacion))
        {
            query = query.Where(c =>
                c.Identificacion.Contains(identificacion));
        }

        var total = await query.CountAsync();

        var datos = await query
            .OrderBy(c => c.Nombre)
            .Skip((pagina - 1) * limite)
            .Take(limite)
            .ToListAsync();

        return new ResultadoPaginaDto<Cliente>
        {
            Datos = datos,
            Paginacion = new PaginacionDto
            {
                Total = total,
                Pagina = pagina,
                Limite = limite,
                TotalPaginas = (int)Math.Ceiling(
                    total / (double)limite)
            }
        };
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}