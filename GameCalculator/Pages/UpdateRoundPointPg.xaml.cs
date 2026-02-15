using GameCalculator.Models;
using GameCalculator.Repositories;
using GameCalculator.ViewModel;

namespace GameCalculator.Pages;

public partial class UpdateRoundPointPg : ContentPage
{
    GameDB game { get; set; }
    ShowPointsVM showPoints = new ShowPointsVM();
    public UpdateRoundPointPg(ShowPointsVM showPointsVM)
    {
        InitializeComponent();
        this.showPoints = showPointsVM;
        game = new GameDB();
        game = GameRepository.GetGame();
        if (game.PlayerCount == PlayerCount.Three)
            frm3.IsVisible = true;
        lbl1.Text = game.PlayerName1;
        lbl2.Text = game.PlayerName2;
        lbl3.Text = game.PlayerName3;

        txt1.Text = game.Scores1[showPointsVM.Index].ToString();
        txt2.Text = game.Scores2[showPointsVM.Index].ToString();
        txt3.Text = game.Scores3[showPointsVM.Index].ToString();
    }

    private async void btnAdd_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txt1.Text) || string.IsNullOrEmpty(txt2.Text))
        {
            await DisplayAlert("Œÿ√", "·« Ì„·ﬂ «Õœ «··«⁄»Ì‰ ﬁÌ„…", " „«„");
            return;
        }

        if (game.PlayerCount == PlayerCount.Three && string.IsNullOrEmpty(txt3.Text))
        {
            await DisplayAlert("Œÿ√", "·« Ì„·ﬂ «Õœ «··«⁄»Ì‰ ﬁÌ„…", " „«„");
            return;
        }

        if (GameRepository.UpdateRound(showPoints.Index, Convert.ToInt32(txt1.Text), Convert.ToInt32(txt2.Text), Convert.ToInt32(txt3.Text)))
            await Navigation.PopAsync();
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}