using sistema_de_polizas_auto.Dtos.Common;
using sistema_de_polizas_auto.Dtos.Polizas;
using sistema_de_polizas_auto.Models;
using sistema_de_polizas_auto.Repositories.Interfaces;
using sistema_de_polizas_auto.Services.Interfaces;

namespace sistema_de_polizas_auto.Services;

public class PolizaService : IPolizaService
{
    private readonly IPolizaRepository _polizaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IVehiculoService _vehiculoService;
    private readonly ICoberturaRepository _coberturaRepository;

    public PolizaService(
        IPolizaRepository polizaRepository,
        IClienteRepository clienteRepository,
        IVehiculoService vehiculoService,
        ICoberturaRepository coberturaRepository)
    {
        _polizaRepository = polizaRepository;
        _clienteRepository = clienteRepository;
        _vehiculoService = vehiculoService;
        _coberturaRepository = coberturaRepository;
    }

    public async Task<ResponseDto> EmitirAsync(EmitirRequestDto request){
        var cliente = await _clienteRepository.ObtenerPorIdAsync(
            request.ClienteId);

        if (cliente == null)
        {
            throw new KeyNotFoundException("El cliente no existe.");
        }

        if (request.CoberturaIds == null ||
            request.CoberturaIds.Count == 0)
        {
            throw new ArgumentException("Debe elegir al menos una cobertura.");
        }

        var coberturaIds = request.CoberturaIds
            .Distinct()
            .ToList();

        var resultado = await _coberturaRepository
            .ObtenerPorIdsAsync(coberturaIds);

        if (resultado.IdsNoEncontrados.Count > 0)
        {
            throw new ArgumentException(
                $"Las siguientes coberturas no existen: " +
                $"{string.Join(", ", resultado.IdsNoEncontrados)}.");
        }

        var coberturas = resultado.Coberturas;

        var vehiculo = new Vehiculo
        {
            Placa = request.Placa,
            Marca = request.Marca,
            Modelo = request.Modelo,
            Anio = request.Anio,
            ValorComercial = request.ValorComercial
        };

        vehiculo = await _vehiculoService.Agregar(vehiculo);

        var sumaAsegurada = vehiculo.ValorComercial;
        var primaTotal = coberturas.Sum(
            c => c.MontoCobertura);

        var poliza = new Poliza
        {
            ClienteId = cliente.Id,
            VehiculoId = vehiculo.Id,
            FechaEmision = DateTime.UtcNow.AddHours(-6),
            SumaAsegurada = sumaAsegurada,
            PrimaTotal = primaTotal,
            PolizasCoberturas = coberturas
                .Select(c => new PolizaCobertura
                {
                    CoberturaId = c.Id
                })
                .ToList()
        };

        poliza = await _polizaRepository
            .CrearAsync(poliza);

        poliza.NumeroPoliza = $"POL-{poliza.Id:D6}";

        poliza = await _polizaRepository.ActualizarAsync(poliza);

        return new ResponseDto
        {
            Id = poliza.Id,
            NumeroPoliza = poliza.NumeroPoliza,
            ClienteId = poliza.ClienteId,
            VehiculoId = poliza.VehiculoId,
            FechaEmision = poliza.FechaEmision,
            SumaAsegurada = poliza.SumaAsegurada,
            PrimaTotal = poliza.PrimaTotal
        };
    }

    public async Task<DetalleResponseDto?> ObtenerPorIdAsync(int id)
    {
        var poliza = await _polizaRepository
            .ObtenerPorIdAsync(id);

        if (poliza == null)
        {
            return null;
        }

        return new DetalleResponseDto
        {
            Id = poliza.Id,
            NumeroPoliza = poliza.NumeroPoliza,
            FechaEmision = poliza.FechaEmision,
            SumaAsegurada = poliza.SumaAsegurada,
            PrimaTotal = poliza.PrimaTotal,

            Cliente = new DetalleResponseDto.ClienteDto
            {
                Id = poliza.Cliente.Id,
                Nombre = poliza.Cliente.Nombre,
                Identificacion = poliza.Cliente.Identificacion,
                Correo = poliza.Cliente.Correo
            },

            Vehiculo = new DetalleResponseDto.VehiculoDto
            {
                Id = poliza.Vehiculo.Id,
                Placa = poliza.Vehiculo.Placa,
                Marca = poliza.Vehiculo.Marca,
                Modelo = poliza.Vehiculo.Modelo,
                Anio = poliza.Vehiculo.Anio,
                ValorComercial = poliza.Vehiculo.ValorComercial
            },

            Coberturas = poliza.PolizasCoberturas
                .Select(pc => new DetalleResponseDto.CoberturaDto
                {
                    Id = pc.Cobertura.Id,
                    Nombre = pc.Cobertura.Nombre,
                    MontoCobertura = pc.Cobertura.MontoCobertura
                })
                .ToList()
        };
    }

    public async Task<ResultadoPaginaDto<HistorialResponseDto>> ObtenerAsync(
    int pagina,
    int limite)
    {
        var resultado = await _polizaRepository
            .ObtenerAsync(pagina, limite);

        return new ResultadoPaginaDto<HistorialResponseDto>
        {
            Datos = resultado.Datos
                .Select(p => new HistorialResponseDto
                {
                    Id = p.Id,
                    NumeroPoliza = p.NumeroPoliza,

                    Cliente = new HistorialResponseDto.ClienteResumenDto
                    {
                        Id = p.Cliente.Id,
                        Nombre = p.Cliente.Nombre
                    },

                    Vehiculo = new HistorialResponseDto.VehiculoResumenDto
                    {
                        Id = p.Vehiculo.Id,
                        Marca = p.Vehiculo.Marca,
                        Modelo = p.Vehiculo.Modelo
                    },

                    FechaEmision = p.FechaEmision,
                    SumaAsegurada = p.SumaAsegurada,
                    PrimaTotal = p.PrimaTotal
                })
                .ToList(),

            Paginacion = resultado.Paginacion
        };
    }
}