using System.ComponentModel;
using McpWeather.Application.Interfaces;
using ModelContextProtocol.Server;

namespace McpWeather.Server
{
    [McpServerToolType]
    public class WeatherTool(IWeatherApiService weatherApiService)
    {
        [McpServerTool, Description("Get weather alerts for a specific US state")]
        public async Task<string> GetWeatherAlertsAsync(
            [Description("The two-letter US state code (e.g., 'CA' for California)")]
            string state
        )
        {
            var result = await weatherApiService.GetAlertByStateAsync(state) ?? new List<Domain.ValueObjects.WeatherAlert>();

            if (!result.Any())
            {
                return "No alerts";
            }

            var alertStr = result.Select(
                v =>
                {
                    return $"""
                        Event: {v.Event}
                        Area: {v.AreaDescription}
                        Severity: {v.Severity}
                        Description: {v.Description}
                        Instruction: {v.Instruction}
                        """;
                }
            );

            return string.Join("\n--\n", alertStr);
        }
    }
}