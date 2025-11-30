using System.Text.Json.Serialization;
using McpWeather.Domain.ValueObjects;

namespace McpWeather.Infrastructure.ExternalServices.DTOs
{
    public class UsGovWeatherAlertProperties
    {
        [JsonPropertyName("event")]
        public string? Event { get; set; }

        [JsonPropertyName("areaDesc")]
        public string? AreaDesc { get; set; }
        
        [JsonPropertyName("severity")]
        public string? Severity { get; set; }
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("instruction")]
        public string? Instruction { get; set; }

        public WeatherAlert toDomain()
        {
            return new WeatherAlert(
                Event ?? string.Empty,
                AreaDesc ?? string.Empty,
                Severity ?? string.Empty,
                Description ?? string.Empty,
                Instruction ?? string.Empty
            );
        }
    }
}