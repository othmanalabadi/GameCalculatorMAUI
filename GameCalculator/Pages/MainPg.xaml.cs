using GameCalculator.Models;
using GameCalculator.Repositories;
using System.Security.AccessControl;
using System.Threading.Tasks;

namespace GameCalculator.Pages;

public partial class MainPg : ContentPage
{
    public MainPg()
    {
        InitializeComponent();
    }

    private async void btnStartGame_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtPlayerOneName.Text) || string.IsNullOrEmpty(txtPlayerTowName.Text))
        {
            await DisplayAlertAsync("Œÿ√!", "«œŒ· Ã„Ì⁄ «”„«¡ «··«⁄»Ì‰", " „«„");
            return;
        }

        if (rdoPlayer3.IsChecked && string.IsNullOrEmpty(txtPlayerThreeName.Text))
        {
            await DisplayAlertAsync("Œÿ√!", "«œŒ· Ã„Ì⁄ «”„«¡ «··«⁄»Ì‰", " „«„");
            return;
        }

        var game = new GameDB
        {
            GameGuid = Guid.NewGuid(),
            PlayerName1 = txtPlayerOneName.Text,
            PlayerName2 = txtPlayerTowName.Text,
            PlayerName3 = txtPlayerThreeName.Text,
            GameType = (rdoType1.IsChecked) ? GameType.Cards : GameType.Domino,
            PlayerCount=(rdoPlayer3.IsChecked)? PlayerCount.Three :PlayerCount.Tow,
        };

        var result = GameRepository.StartGame(game);
        if (result)
        {
            if (rdoPlayer3.IsChecked)
                Application.Current!.Windows[0].Page = new NavigationPage(new ThreePlayersPg());
            else
                Application.Current!.Windows[0].Page = new NavigationPage(new TowPlayersPg());
        }
    }

    private void rdoPlayer2_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        borPlayerThree.IsVisible = false;
    }

    private void rdoPlayer3_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        borPlayerThree.IsVisible = true;
    }

    private void btnLog_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new LogPg());
    }

    private async void btnInfo_Clicked(object sender, EventArgs e)
    {
      await  DisplayAlertAsync("„⁄·Ê„«  «·„»—„Ã:", "«·„»—„Ã: ⁄À„«‰ ⁄»œ «·” «— ‘Â«»\n«·«Ì„Ì·: othmanalabadi93@gamil.com\nÂ« ›: 9647719869527+", "«ÿ·⁄ ");
    }
}