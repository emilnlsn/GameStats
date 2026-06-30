using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using GameStats.Models;
using GameStats.Services;

namespace GameStats.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Achievement> Achievements { get; set; } = new ObservableCollection<Achievement>();
    public ObservableCollection<Game> Games { get; set; } = new ObservableCollection<Game>();
    [ObservableProperty]
    private Game _selectedGame;

    public MainWindowViewModel()
    {
        Games.Add(new Game{Id = 252490, Name = "Rust"});
        Games.Add(new Game{Id = 440, Name = "Team Fortress 2"});
    }
    
    public async void UpdateAchievements(Game game)
    {
        Achievements.Clear();
        GetGlobalAchievementPercentagesForAppResult gameAchievements =
            JsonSerializer.Deserialize<GetGlobalAchievementPercentagesForAppResult>(
                await AchievementService.GetAchievements(game.Id));
        foreach (var achievement in gameAchievements.AchievementPercentages.Achievements)
        {
            Achievements.Add(achievement);
        }
    }
}