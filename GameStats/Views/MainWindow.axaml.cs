using System;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GameStats.Models;
using GameStats.Services;
using GameStats.ViewModels;

namespace GameStats.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
    
    private void FetchHandler(object? sender, RoutedEventArgs e)
    {
        
        if (DataContext is MainWindowViewModel viewModel)
        {
            if (viewModel.SelectedGame == null) return;
            viewModel.UpdateAchievements(viewModel.SelectedGame);
        }
    }
}