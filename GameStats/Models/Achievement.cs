using System.Text.Json.Serialization;

namespace GameStats.Models;

public class Achievement
{
    [JsonPropertyName("name")]
    public string Name { get; init; }
    
    [JsonPropertyName("percent")]
    public string Percent { get; init; }
    
    public string DisplayName => Name.Replace('_', ' ');
}