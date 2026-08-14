using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Data;
using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;

namespace sistema_de_polizas_auto.Repositories;

public class CoberturaRepository : ICoberturaRepository
{
    private readonly AppDbContext _context;

    public CoberturaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoPaginaDto<Cobertura>> ObtenerAsync(
        int pagina,
        int limite,
        string? nombre = null)
    {
        var query = _context.Coberturas
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            query = query.Where(c =>
                c.Nombre.Contains(nombre));
        }

        var total = await query.CountAsync();

        var datos = await query
            .OrderBy(c => c.Nombre)
            .Skip((pagina - 1) * limite)
            .Take(limite)
            .ToListAsync();

        return new ResultadoPaginaDto<Cobertura>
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

    public async Task<(List<Cobertura> Coberturas, List<int> IdsNoEncontrados)> ObtenerPorIdsAsync(
        IEnumerable<int> ids)
    {
        var idsSolicitados = ids.Distinct().ToList();

        var coberturas = await _context.Coberturas
            .AsNoTracking()
            .Where(c => idsSolicitados.Contains(c.Id))
            .ToListAsync();

        var idsEncontrados = coberturas
            .Select(c => c.Id)
            .ToHashSet();

        var idsNoEncontrados = idsSolicitados
            .Where(id => !idsEncontrados.Contains(id))
            .ToList();

        return (coberturas, idsNoEncontrados);
    }
}