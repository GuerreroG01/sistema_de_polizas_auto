using Microsoft.EntityFrameworkCore;
using sistema_de_polizas_auto.Data;
using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;

namespace sistema_de_polizas_auto.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly AppDbContext _context;

    public VehiculoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
    {
        return await _context.Vehiculos
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<ResultadoPaginaDto<Vehiculo>> ObtenerAsync(
        int pagina,
        int limite,
        string? placa = null)
    {
        var query = _context.Vehiculos
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(placa))
        {
            query = query.Where(v =>
                v.Placa.Contains(placa));
        }

        var total = await query.CountAsync();

        var datos = await query
            .OrderBy(v => v.Placa)
            .Skip((pagina - 1) * limite)
            .Take(limite)
            .ToListAsync();

        return new ResultadoPaginaDto<Vehiculo>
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

    public async Task<bool> ExistePlacaAsync(string placa)
    {
        return await _context.Vehiculos
            .AnyAsync(v => v.Placa == placa);
    }

    public async Task AgregarAsync(Vehiculo vehiculo)
    {
        await _context.Vehiculos.AddAsync(vehiculo);
        await _context.SaveChangesAsync();
    }
}