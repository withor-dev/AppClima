using System.Text.Json.Serialization;

namespace ClimaAPI.DTOs.Integration;

public class OpenWeatherResponseDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("main")]
    public MainDataDto Main { get; set; }
}