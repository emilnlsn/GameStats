using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GameStats.Models;

public class AchievementPercentages
{
    [JsonPropertyName("achievements")]
    public List<Achievement> Achievements { get; init; }
}