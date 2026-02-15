using GameCalculator.Models;
using GameCalculator.Repositories;
using System.Threading.Tasks;

namespace GameCalculator.Pages;

public partial class AddRoundPointPg : ContentPage
{
    GameDB game = new GameDB();

    public AddRoundPointPg()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        game = GameRepository.GetGame();
        if (game.PlayerCount == PlayerCount.Three)
            frm3.IsVisible = true;

        if (game.GameType == GameType.Cards)
            lblInfo.IsVisible = true;

        lbl1.Text = game.PlayerName1;
        lbl2.Text = game.PlayerName2;
        lbl3.Text = game.PlayerName3;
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

        game.Scores1.Add(Convert.ToInt32(txt1.Text));
        game.Scores2.Add(Convert.ToInt32(txt2.Text));
        game.Scores3.Add(Convert.ToInt32(txt3.Text));
        GameRepository.UpdateGameDB(game);
        await Navigation.PopAsync();
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}