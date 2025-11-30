using System.Text.Json.Serialization;

namespace McpWeather.Infrastructure.ExternalServices.DTOs
{
    public class UsGovWeatherAlertApiResponse
    {
        [JsonPropertyName("features")]
        public IList<UsGovWeatherFeature> Features { get; set; } = new List<UsGovWeatherFeature>();
    }
}