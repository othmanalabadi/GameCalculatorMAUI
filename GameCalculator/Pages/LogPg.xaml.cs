using GameCalculator.Models;
using GameCalculator.Repositories;
using GameCalculator.ViewModel;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace GameCalculator.Pages;

public partial class LogPg : ContentPage
{
    private ObservableCollection<ShowLogVM> lsDataSource = new();

    public LogPg()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var logs = await Task.Run(() => GameRepository.GetLogGames());
        if (logs == null) return;

        var data = logs
            .OrderByDescending(x => x.HistoryGame)
            .Select(item => new ShowLogVM
            {
                GameType = item.GameType == GameType.Cards ? "æÑÞ" : "ÏæãäÉ",
                Between = item.GameInfo,
                Win = item.Win,
                History = item.HistoryGame.ToString("yyyy/MM/dd")
            })
            .ToList();
        

        MainThread.BeginInvokeOnMainThread(() =>
        {
            lsDataSource.Clear();
            lsShowUI.ItemsSource = data;
        });
    }

}