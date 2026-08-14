using System.Text.Json.Serialization;

namespace sistema_de_polizas_auto.Models;

public class Cobertura
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public decimal MontoCobertura { get; set; }
    [JsonIgnore]
    public ICollection<PolizaCobertura> PolizasCoberturas { get; set; } = new List<PolizaCobertura>();
}