using GameCalculator.Models;

namespace GameCalculator.Repositories
{
    public class GameRepository : GeneraicRepository
    {
        /* ===================== Game ===================== */

        public static GameDB GetGame()
        {
            var json = ReadTextFile(FileName.DbFile);

            if (string.IsNullOrWhiteSpace(json))
                return null;

            return ConvertJsonToObject<GameDB>(json);
        }

        public static bool StartGame(GameDB game)
        {

            if (game == null) return false;
            else
                return WriteTextFile(FileName.DbFile, ConvertObjectToJson(game));
        }

        public static bool UpdateGameDB(GameDB game)
        {

            if (game == null) return false;
            else
                return WriteTextFile(FileName.DbFile, ConvertObjectToJson(game));
        }

        /* ===================== Add Round ===================== */

        public static bool AddNewRound(int p1, int p2)
            => AddRoundInternal(p1, p2, null);

        public static bool AddNewRound(int p1, int p2, int p3)
            => AddRoundInternal(p1, p2, p3);

        private static bool AddRoundInternal(int p1, int p2, int? p3)
        {
            try
            {
                var game = GetGame();

                game.Scores1 ??= new List<int>();
                game.Scores2 ??= new List<int>();
                game.Scores3 ??= new List<int>();

                game.Scores1.Add(p1);
                game.Scores2.Add(p2);
                if (p3.HasValue)
                    game.Scores3.Add(p3.Value);

                WriteTextFile(FileName.DbFile, ConvertObjectToJson(game));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /* ===================== Update Round ===================== */

        public static bool UpdateRound(int index, int p1, int p2)
            => UpdateRoundInternal(index, p1, p2, null);

        public static bool UpdateRound(int index, int p1, int p2, int p3)
            => UpdateRoundInternal(index, p1, p2, p3);

        private static bool UpdateRoundInternal(int index, int p1, int p2, int? p3)
        {
            var game = GetGame();

            if (!IsValidIndex(game, index))
                return false;

            game.Scores1[index] = p1;
            game.Scores2[index] = p2;
            if (p3.HasValue)
                game.Scores3[index] = p3.Value;

            WriteTextFile(FileName.DbFile, ConvertObjectToJson(game));
            return true;
        }

        /* ===================== Delete Round ===================== */

        public static bool DeleteRound(int index)
            => DeleteRoundInternal(index, false);

        public static bool DeleteRoundWithThreePlayers(int index)
            => DeleteRoundInternal(index, true);

        private static bool DeleteRoundInternal(int index, bool hasThirdPlayer)
        {
            var game = GetGame();

            if (!IsValidIndex(game, index))
                return false;

            game.Scores1.RemoveAt(index);
            game.Scores2.RemoveAt(index);
            if (hasThirdPlayer)
                game.Scores3.RemoveAt(index);

            WriteTextFile(FileName.DbFile, ConvertObjectToJson(game));
            return true;
        }

        private static bool IsValidIndex(GameDB game, int index)
        {
            return game != null &&
                   index >= 0 &&
                   game.Scores1 != null &&
                   index < game.Scores1.Count;
        }

        /* ===================== Logs ===================== */

        public static List<LogGame> GetLogGames()
        {
            var json = ReadTextFile(FileName.LogGameFile);

            if (string.IsNullOrWhiteSpace(json))
                return new List<LogGame>();

            return ConvertJsonToList<LogGame>(json);
        }

        public static bool AddLogGame(LogGame logGame)
        {
            try
            {
                var logs = GetLogGames();
                logs.Add(logGame);
                WriteTextFile(FileName.LogGameFile, ConvertObjectToJson(logs));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /* ===================== Clean ===================== */

        public static bool CleanGame()
            => DeleteTextFile(FileName.DbFile);

        public static bool CleanLogs()
            => DeleteTextFile(FileName.LogGameFile);

        public static bool CleanAllData()
            => CleanGame() && CleanLogs();
    }
}
