using FlappyBird.Game;

namespace FlappyBird.Tests
{
    /// <summary>Skor, rekor, seviye ve hız kuralları.</summary>
    public static class GameStateTests
    {
        public static void StartsReadyAtLevelOne()
        {
            var s = new GameState(7);
            Assert.Equal(GameStatus.Ready, s.Status, "Status");
            Assert.Equal(0, s.Score, "Score");
            Assert.Equal(1, s.Level, "Level");
            Assert.Equal(GameState.StartSpeed, s.Speed, "Speed");
            Assert.Equal(7, s.HighScore, "HighScore");
            Assert.True(!s.IsNewHighScore, "başta yeni rekor olmamalı");
        }

        public static void LevelUpEveryFivePoints()
        {
            var s = new GameState(0);
            for (int i = 1; i < GameState.PointsPerLevel; i++)
                Assert.True(!s.AddPoint(), i + ". puanda seviye atlanmamalı");

            Assert.True(s.AddPoint(), "5. puanda seviye atlanmalı");
            Assert.Equal(2, s.Level, "Level");
            Assert.Equal(GameState.StartSpeed + GameState.SpeedStep, s.Speed, "Speed");
        }

        public static void SpeedIsCappedAtMax()
        {
            var s = new GameState(0);
            for (int i = 0; i < 500; i++) s.AddPoint();
            Assert.Equal(GameState.MaxSpeed, s.Speed, "Speed");
        }

        public static void BeatingHighScoreSetsFlag()
        {
            var s = new GameState(2);
            s.AddPoint(); s.AddPoint();
            Assert.True(!s.IsNewHighScore, "rekora eşitlemek yeni rekor değil");
            s.AddPoint();
            Assert.True(s.IsNewHighScore, "rekor geçildi");
            Assert.Equal(3, s.HighScore, "HighScore");
        }

        /// <summary>
        /// Rekor kaydı hatasının kökü: Reset() bayrağı siler ama HighScore bellekte kalır.
        /// Bu yüzden "IsNewHighScore ise kaydet" kontrolü, oyun ortasında R'ye basılınca
        /// rekoru kaçırıyordu. Artık HighScoreStore.SaveIfHigher kullanılıyor.
        /// </summary>
        public static void ResetClearsFlagButKeepsHighScore()
        {
            var s = new GameState(0);
            s.AddPoint(); s.AddPoint();
            s.Status = GameStatus.Running;
            s.Reset();
            Assert.True(!s.IsNewHighScore, "Reset bayrağı siler");
            Assert.Equal(2, s.HighScore, "HighScore bellekte kalır");
            Assert.Equal(0, s.Score, "Score");
            Assert.Equal(GameStatus.Ready, s.Status, "Status");
        }
    }
}
