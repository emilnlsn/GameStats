using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace GameStats.Services;

public class AchievementService
{
    static readonly HttpClient client = new HttpClient();

    public static async Task<string> GetAchievements(int gameId)
    {
        try
        {
            using HttpResponseMessage response = await client.GetAsync("https://api.steampowered.com/ISteamUserStats/GetGlobalAchievementPercentagesForApp/v0002/?gameid=" + gameId +"&format=json");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            return responseBody;
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("\nException Caught!");
            Console.WriteLine("Message :{0} ", e.Message);
            return null;
        }
    }
}