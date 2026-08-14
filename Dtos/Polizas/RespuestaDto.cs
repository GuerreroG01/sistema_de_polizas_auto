namespace sistema_de_polizas_auto.Dtos.Polizas;

public class ResponseDto
{
    public int Id { get; set; }

    public string NumeroPoliza { get; set; } = string.Empty;

    public int ClienteId { get; set; }

    public int VehiculoId { get; set; }

    public DateTime FechaEmision { get; set; }

    public decimal SumaAsegurada { get; set; }

    public decimal PrimaTotal { get; set; }
}