using System.Text.Json.Serialization;

namespace sistema_de_polizas_auto.Models;

public class Vehiculo
{
    public int Id { get; set; }

    public string Placa { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public int Anio { get; set; }

    public decimal ValorComercial { get; set; }
    [JsonIgnore]
    public ICollection<Poliza> Polizas { get; set; } = new List<Poliza>();
}