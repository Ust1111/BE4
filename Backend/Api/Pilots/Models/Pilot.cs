namespace LR3.Backend.Models;
using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Team
{
    RedBull,
    Ferrari,
    Mercedes,
    McLaren,
    Audi,
    Alpine,
    Williams,
    RacingBulls,
    AstonMartin,
    Haas,
    Cadilac
}

public class Pilot
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Description { get; set; }
    public Team Team { get; set; }
    public DateTime CreatedAt { get; init; } 
}