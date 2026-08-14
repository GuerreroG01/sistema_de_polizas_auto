namespace sistema_de_polizas_auto.Dtos.Polizas;

public class EmitirRequestDto
{
    public int ClienteId { get; set; }

    public string Placa { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public int Anio { get; set; }

    public decimal ValorComercial { get; set; }

    public List<int> CoberturaIds { get; set; } = new();
}