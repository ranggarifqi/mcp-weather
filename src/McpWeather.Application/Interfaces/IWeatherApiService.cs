using System.Text.Json;
using McpWeather.Domain.ValueObjects;

namespace McpWeather.Application.Interfaces
{
    public interface IWeatherApiService
    {
        Task<IList<WeatherAlert>> GetAlertByStateAsync(string state);
    }
}