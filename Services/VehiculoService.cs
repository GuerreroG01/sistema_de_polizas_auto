using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Services;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _vehiculoRepository;

    public VehiculoService(IVehiculoRepository vehiculoRepository)
    {
        _vehiculoRepository = vehiculoRepository;
    }

    public async Task<ResultadoPaginaDto<Vehiculo>> ObtenerVehiculos(
        int pagina,
        int limite,
        string? placa = null)
    {
        return await _vehiculoRepository.ObtenerAsync(
            pagina,
            limite,
            placa);
    }

    public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
    {
        return await _vehiculoRepository.ObtenerPorIdAsync(id);
    }

    public async Task<bool> ExistePlacaAsync(string placa)
    {
        return await _vehiculoRepository.ExistePlacaAsync(placa);
    }

    public async Task<Vehiculo> Agregar(Vehiculo vehiculo)
    {
        if (string.IsNullOrWhiteSpace(vehiculo.Placa))
        {
            throw new ArgumentException("La placa es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(vehiculo.Marca))
        {
            throw new ArgumentException("La marca es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(vehiculo.Modelo))
        {
            throw new ArgumentException("El modelo es obligatorio.");
        }

        if (vehiculo.Anio <= 0)
        {
            throw new ArgumentException(
                "El año del vehículo no es válido.");
        }

        if (vehiculo.ValorComercial <= 0)
        {
            throw new ArgumentException(
                "El valor comercial debe ser mayor a cero.");
        }

        var existePlaca = await _vehiculoRepository
            .ExistePlacaAsync(vehiculo.Placa);

        if (existePlaca)
        {
            throw new ArgumentException(
                "La placa ya está registrada.");
        }

        await _vehiculoRepository.AgregarAsync(vehiculo);

        return vehiculo;
    }
}