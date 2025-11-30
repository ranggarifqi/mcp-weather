namespace McpWeather.Domain.ValueObjects
{
    public class WeatherAlert(string eventName, string areaDescription, string severity, string description, string instruction)
    {
        public string Event { get; set; } = eventName;
        public string AreaDescription { get; set; } = areaDescription;
        public string Severity { get; set; } = severity;
        public string Description { get; set; } = description;
        public string Instruction { get; set; } = instruction;
        
    }
}