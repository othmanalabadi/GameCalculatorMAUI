using System;
using System.Collections.Generic;
using System.Text;

namespace GameCalculator.Models
{
    public class FileName
    {
        public const string DbFile = "Games.txt";
        public const string LogGameFile = "LogGame.txt";

    }
    public enum GameType
    {
        Cards = 1,
        Domino = 2
       
    }

    public enum PlayerCount
    {
        Tow = 2,
        Three = 3,
    }


    public class GameDB
    {
        public Guid GameGuid { get; set; } = Guid.NewGuid();
        public GameType GameType { get; set; } = GameType.Cards;
        public PlayerCount PlayerCount { get; set; } =PlayerCount.Tow;
        public string? PlayerName1 { get; set; }
        public string? PlayerName2 { get; set; }
        public string? PlayerName3 { get; set; }
        public List<int> Scores1 { get; set; } = new List<int>();
        public List<int> Scores2 { get; set; } = new List<int>();
        public List<int> Scores3 { get; set; } = new List<int>();
        public int TotalScore1 => Scores1.Sum();
        public int TotalScore2 => Scores2.Sum();
        public int TotalScore3 => Scores3.Sum();
        public int RoundCount => Scores1.Count;
    }

    public class LogGame
    {
        public Guid LogGuid { get; set; }
        public string? GameInfo { get; set; }
        public string? Win { get; set; }
        public DateTime HistoryGame { get; set; }
        public GameType GameType { get; set; }
    }
}
