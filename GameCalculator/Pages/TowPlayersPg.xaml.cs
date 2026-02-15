using GameCalculator.Models;
using GameCalculator.Repositories;
using GameCalculator.ViewModel;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace GameCalculator.Pages;

public partial class TowPlayersPg : ContentPage
{
    ObservableCollection<ShowPointsVM> lsDataSource = new ObservableCollection<ShowPointsVM>();
    GameDB game = new GameDB();
    int sum1, sum2;
    public TowPlayersPg()
    {
        InitializeComponent();
    }

    private void btnLog_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new LogPg());
    }

    private void btnAdd_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AddRoundPointPg());
    }

    private async void GoToHome()
    {
        if (GameRepository.CleanGame())
        {
            await Navigation.PopToRootAsync();
            await Navigation.PushAsync(new MainPg());
            return;
        }
    }
    private async void btnCleanData_Clicked(object sender, EventArgs e)
    {
        var log = new LogGame
        {
            LogGuid = Guid.NewGuid(),
            GameType = game.GameType,
            GameInfo = $"{game.PlayerName1} ◊ {game.PlayerName2}",
            HistoryGame = DateTime.Now
        };

        string[] str = { game.PlayerName1, game.PlayerName2 };
        var result = await DisplayActionSheetAsync("„‰ «·›«∆“ø", "«·€«¡", "⁄œ„ «·Õ›Ÿ", str);
        if (result != null)
        {
            if (result != "«·€«¡")
            {
                if (result == str[0])
                {
                    log.Win = str[0];
                    if (GameRepository.AddLogGame(log))
                        GoToHome();
                }
                else if (result == str[1])
                {
                    log.Win = str[1];
                    if (GameRepository.AddLogGame(log))
                        GoToHome();
                }
                else
                    GoToHome();
            }
        }
    }

    private async void lsShowUI_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectItem = e.CurrentSelection.FirstOrDefault();
        if (selectItem == null)
        {
           e = null;
            return;
        }
     

        var point = selectItem as ShowPointsVM;

        var result = await DisplayActionSheetAsync($" „ «Œ Ì«— : {game.PlayerName1}: {point.One} || {game.PlayerName2}: {point.Tow}",null, "«·€«¡" , " ⁄œÌ·", "Õ–›");
        if (result != null)
        {
            if (result != "«·€«¡")
            {
                if (result == "Õ–›")
                {
                    if (GameRepository.DeleteRound(point.Index))
                        OnAppearing();
                }
                else
                {
                    await Navigation.PushAsync(new UpdateRoundPointPg(point));
                }
            }
        }

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
       
        lsDataSource.Clear();
        lsShowUI.ItemsSource = lsDataSource;
        game = GameRepository.GetGame();

        if (game == null)
        {
            Navigation.PushAsync(new MainPg());
            return;
        }


        lblGameCounter.Text = game.RoundCount.ToString();
        lblName1.Text = game.PlayerName1;
        lblName2.Text = game.PlayerName2;
        sum1 = game.TotalScore1;
        sum2 = game.TotalScore2;

        int win1 = game.Scores1.Count(n => n == 0);
        int win2 = game.Scores2.Count(n => n == 0);

        if (game.GameType == GameType.Cards)
        {

            if (win1 > win2)
            {
                int differnce = win1 - win2;
                sum2 += differnce * 25;
            }
            else
            {
                int differnce = win2 - win1;
                sum1 += differnce * 25;
            }
        }

        lblSum1.Text = sum1.ToString();
        lblSum2.Text = sum2.ToString();

        for (int i = 0; i < game.Scores1.Count; i++)
        {
            lsDataSource.Add(new ShowPointsVM
            {
                Index = i,
                One =(game.Scores1[i]!=0)? game.Scores1[i].ToString():"XX",
                Tow =(game.Scores2[i]!=0)? game.Scores2[i].ToString():"XX"
            });
        }

        if (game.GameType == GameType.Cards)
        {

            if (sum1 < sum2)
            {
                lblResult1.Text = "«·«Ê·";
                lblResult2.Text = "«·À«‰Ì";
                lblDeffrent.Text = (sum2 - sum1).ToString();
            }
            else if (sum1 > sum2)
            {
                lblResult1.Text = "«·À«‰Ì";
                lblResult2.Text = "«·«Ê·";
                lblDeffrent.Text = (sum1 - sum2).ToString();
            }
            else
            {
                lblResult1.Text = " ⁄«œ·";
                lblResult2.Text = " ⁄«œ·";
                lblDeffrent.Text = "0";
            }
        }
        else
        {
            if (sum1 > sum2)
            {
                lblResult1.Text = "«·«Ê·";
                lblResult2.Text = "«·À«‰Ì";
                lblDeffrent.Text = (sum2 - sum1).ToString();
            }
            else if (sum1 < sum2)
            {
                lblResult1.Text = "«·À«‰Ì";
                lblResult2.Text = "«·«Ê·";
                lblDeffrent.Text = (sum1 - sum2).ToString();
            }
            else
            {
                lblResult1.Text = " ⁄«œ·";
                lblResult2.Text = " ⁄«œ·";
                lblDeffrent.Text = "0";
            }
        }

    }
}