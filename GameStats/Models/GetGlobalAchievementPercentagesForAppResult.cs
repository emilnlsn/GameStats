using System.Text.Json.Serialization;

namespace GameStats.Models;

public class GetGlobalAchievementPercentagesForAppResult
{
    [JsonPropertyName("achievementpercentages")]
    public AchievementPercentages AchievementPercentages { get; init; }
}