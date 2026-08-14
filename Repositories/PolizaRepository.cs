using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Data;
using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;

namespace sistema_de_polizas_auto.Repositories;

public class PolizaRepository : IPolizaRepository
{
    private readonly AppDbContext _context;

    public PolizaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoPaginaDto<Poliza>> ObtenerAsync(
        int pagina,
        int limite)
    {
        var query = _context.Polizas
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.Vehiculo)
            .AsQueryable();

        var total = await query.CountAsync();

        var datos = await query
            .OrderByDescending(p => p.FechaEmision)
            .Skip((pagina - 1) * limite)
            .Take(limite)
            .ToListAsync();

        return new ResultadoPaginaDto<Poliza>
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

    public async Task<Poliza?> ObtenerPorIdAsync(int id){
        return await _context.Polizas
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.Vehiculo)
            .Include(p => p.PolizasCoberturas)
                .ThenInclude(pc => pc.Cobertura)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Poliza> CrearAsync(Poliza poliza){
        await _context.Polizas.AddAsync(poliza);
        await _context.SaveChangesAsync();

        return poliza;
    }

    public async Task<Poliza> ActualizarAsync(Poliza poliza){
        _context.Polizas.Update(poliza);
        await _context.SaveChangesAsync();

        return poliza;
    }
}