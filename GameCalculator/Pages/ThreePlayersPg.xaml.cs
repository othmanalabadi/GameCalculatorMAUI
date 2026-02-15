using GameCalculator.Models;
using GameCalculator.Repositories;
using GameCalculator.ViewModel;
using System.Collections.ObjectModel;

namespace GameCalculator.Pages;

public partial class ThreePlayersPg : ContentPage
{
    ObservableCollection<ShowPointsVM> lsDataSource = new ObservableCollection<ShowPointsVM>();
    GameDB game = new GameDB();
    public ThreePlayersPg()
    {
        InitializeComponent();
    }
    private void btnLog_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new LogPg());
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
            GameInfo = $"{game.PlayerName1} ◊ {game.PlayerName2} ◊ {game.PlayerName3}",
            HistoryGame = DateTime.Now
        };

        string[] str = { game.PlayerName1, game.PlayerName2, game.PlayerName3 };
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
                else if (result == str[2])
                {
                    log.Win = str[2];
                    if (GameRepository.AddLogGame(log))
                        GoToHome();
                }
                else
                    GoToHome();
            }
        }
    }

    private void btnAdd_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AddRoundPointPg());
    }

    private async void lsShowUI_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectItem = e.CurrentSelection.FirstOrDefault();
        if (selectItem == null)
            return;

        var point = selectItem as ShowPointsVM;

        var result = await DisplayActionSheetAsync($" „ «Œ Ì«— : {point.One} ◊ {point.Tow} ◊ {point.Three}", "«·€«¡", " ⁄œÌ·", "Õ–›");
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

        string name1 = game.PlayerName1;
        string name2 = game.PlayerName2;
        string name3 = game.PlayerName3;
        lblName1.Text = name1;
        lblName2.Text = name2;
        lblName3.Text = name3;

        int sum1 = game.TotalScore1;
        int sum2 = game.TotalScore2;
        int sum3 = game.TotalScore3;
        lblSum1.Text = sum1.ToString();
        lblSum2.Text = sum2.ToString();
        lblSum3.Text = sum3.ToString();
        int different = 0;

        for (int i = 0; i < game.Scores1.Count; i++)
        {
            lsDataSource.Add(new ShowPointsVM
            {
                Index = i,
                One = (game.Scores1[i] != 0) ? game.Scores1[i].ToString() : "XX",
                Tow = (game.Scores2[i] != 0) ? game.Scores2[i].ToString() : "XX",
                Three = (game.Scores3[i] != 0) ? game.Scores3[i].ToString() : "XX"
            });
        }

        //string f = "«·«Ê·", s = "«·À«‰Ì", t = "«·À«·À", /*ff = "«·—«»⁄",*/ e = " ⁄«œ·";

        int a = sum1;
        int b = sum2;
        int c = sum3;
        string player1, player2, player3;
        player1 = player2 = player3 = " ⁄«œ·";
        if (game.Scores1.Count > 0)
        {
            Dictionary<string, int> variables = new Dictionary<string, int>
                {
                    { name1, a },
                    { name2, b },
                    { name3, c },
                };

            var sortedVariables = variables.OrderBy(pair => pair.Value);

            int win1 = game.Scores1.Count(n => n == 0);
            int win2 = game.Scores2.Count(n => n == 0);
            int win3 = game.Scores3.Count(n => n == 0);

            if (game.GameType == GameType.Cards)
            {
                // «·›«∆“ = «·√ﬁ· ‰ﬁ«ÿ
                player1 = sortedVariables.ElementAt(0).Key; // √ﬁ· „Ã„Ê⁄
                player2 = sortedVariables.ElementAt(1).Key;
                player3 = sortedVariables.ElementAt(2).Key; // √⁄·Ï „Ã„Ê⁄
                different = sortedVariables.ElementAt(1).Value - sortedVariables.ElementAt(0).Value;
            }
            else
            {
                // «·›«∆“ = «·«⁄·Ï ‰ﬁ«ÿ (ﬂ„« ÂÊ „ÊÃÊœ ⁄‰œﬂ)
                player1 = sortedVariables.ElementAt(0).Key; // √ﬁ· „Ã„Ê⁄
                player2 = sortedVariables.ElementAt(1).Key;
                player3 = sortedVariables.ElementAt(2).Key; // √⁄·Ï „Ã„Ê⁄
                different = sortedVariables.ElementAt(1).Value - sortedVariables.ElementAt(0).Value;
            }

        }


        lblResult1.Text = player1;
        lblResult2.Text = player2;
        lblResult3.Text = player3;
        lblDifferent.Text = different.ToString();

    }
}