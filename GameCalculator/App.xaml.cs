using GameCalculator.Models;
using GameCalculator.Pages;
using GameCalculator.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace GameCalculator
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            var game = GameRepository.GetGame();
            if (game != null)
            {
                if (game.PlayerCount == PlayerCount.Tow)
                    MainPage = new NavigationPage(new TowPlayersPg());
                else
                    MainPage = new NavigationPage(new ThreePlayersPg());

            }
            else
                MainPage = new NavigationPage(new MainPg());
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new MainPg());
        //}
    }
}