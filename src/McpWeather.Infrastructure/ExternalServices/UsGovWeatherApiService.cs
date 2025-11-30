using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using McpWeather.Application.Interfaces;
using McpWeather.Domain.ValueObjects;
using McpWeather.Infrastructure.Extensions;
using McpWeather.Infrastructure.ExternalServices.DTOs;

namespace McpWeather.Infrastructure.ExternalServices
{
    public class UsGovWeatherApiService : IWeatherApiService
    {
        private readonly HttpClient _httpClient;

        public UsGovWeatherApiService()
        {
            _httpClient = new HttpClient() { BaseAddress = new Uri("https://api.weather.gov") };
            _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("weather-tool", "1.0"));
        }
        public async Task<IList<WeatherAlert>> GetAlertByStateAsync(string state)
        {
            var response = await _httpClient.GetAsync($"/alerts/active/area/{state}");
            response.EnsureSuccessStatusCode();
            
            var responseBody = await response.Content.ReadFromJsonAsync<UsGovWeatherAlertApiResponse>();

            var alertProperties = responseBody?.Features
                .Where(f => f.Properties != null)
                .Select(f => f.Properties!)
                .ToList() ?? new List<UsGovWeatherAlertProperties>();

            var weatherAlerts = alertProperties.Select(ap => ap.toDomain()).ToList();

            return weatherAlerts;
        }
    }
}