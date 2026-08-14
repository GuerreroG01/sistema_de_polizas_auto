using System.Text.Json.Serialization;

namespace sistema_de_polizas_auto.Models;

public class Cliente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Identificacion { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    [JsonIgnore]
    public ICollection<Poliza> Polizas { get; set; } = new List<Poliza>();
}