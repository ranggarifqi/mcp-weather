using System.Text.Json.Serialization;

namespace McpWeather.Infrastructure.ExternalServices.DTOs
{
    public class UsGovWeatherFeature
    {
        [JsonPropertyName("properties")]
        public UsGovWeatherAlertProperties? Properties { get; set; }
    }
}