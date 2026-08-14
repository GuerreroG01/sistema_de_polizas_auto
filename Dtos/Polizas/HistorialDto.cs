public class HistorialResponseDto
{
    public int Id { get; set; }

    public string NumeroPoliza { get; set; } = string.Empty;

    public ClienteResumenDto Cliente { get; set; } = new();

    public VehiculoResumenDto Vehiculo { get; set; } = new();

    public DateTime FechaEmision { get; set; }

    public decimal SumaAsegurada { get; set; }

    public decimal PrimaTotal { get; set; }


    public class ClienteResumenDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;
    }

    public class VehiculoResumenDto
    {
        public int Id { get; set; }

        public string Marca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;
    }
}