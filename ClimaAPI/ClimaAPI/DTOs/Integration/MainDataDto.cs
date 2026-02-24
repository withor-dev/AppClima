using System.Text.Json.Serialization;

namespace ClimaAPI.DTOs.Integration;

public class MainDataDto
{
    [JsonPropertyName("temp")]
    public double Temperatura { get; set; }

    [JsonPropertyName("temp_min")]
    public double TemperaturaMinima { get; set; }

    [JsonPropertyName("temp_max")]
    public double TemperaturaMaxima { get; set; }
}