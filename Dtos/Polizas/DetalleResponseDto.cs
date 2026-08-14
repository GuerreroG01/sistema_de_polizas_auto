namespace sistema_de_polizas_auto.Dtos.Polizas;

public class DetalleResponseDto
{
    public int Id { get; set; }

    public string NumeroPoliza { get; set; } = string.Empty;

    public DateTime FechaEmision { get; set; }

    public decimal SumaAsegurada { get; set; }

    public decimal PrimaTotal { get; set; }

    public ClienteDto Cliente { get; set; } = new();

    public VehiculoDto Vehiculo { get; set; } = new();

    public List<CoberturaDto> Coberturas { get; set; } = new();


    public class ClienteDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Identificacion { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;
    }

    public class VehiculoDto
    {
        public int Id { get; set; }

        public string Placa { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public int Anio { get; set; }

        public decimal ValorComercial { get; set; }
    }

    public class CoberturaDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal MontoCobertura { get; set; }
    }
}