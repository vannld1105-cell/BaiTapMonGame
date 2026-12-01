namespace GoblinGame
{
    /// <summary>Kết quả trận gần nhất, chuyển từ scene Battle sang scene GameOver.</summary>
    public static class GameResult
    {
        public static bool HasResult;
        public static bool Won;
        public static int Kills;
        public static int WavesCleared;
        public static int TotalWaves;
        public static float DurationSeconds;
    }
}
