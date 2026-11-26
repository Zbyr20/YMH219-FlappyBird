namespace FlappyBird.Game
{
    public enum GameStatus
    {
        Ready,      // oyun başlamayı bekliyor
        Running,    // oyun oynanıyor
        Paused,     // duraklatıldı
        GameOver    // çarpışma oldu
    }

    /// <summary>
    /// Skor, seviye, hız ve oyun durumunu tek yerde tutan sınıf.
    /// Arayüz bu bilgileri doğrudan alanlardan değil, bu sınıfın özelliklerinden okur.
    /// </summary>
    public class GameState
    {
        public const float StartSpeed = 3.0f;
        public const float SpeedStep = 0.5f;
        public const float MaxSpeed = 8.0f;
        public const int PointsPerLevel = 5;

        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int Level { get; private set; }
        public float Speed { get; private set; }
        public GameStatus Status { get; set; }

        /// <summary>Bu oyunda yeni rekor kırıldı mı?</summary>
        public bool IsNewHighScore { get; private set; }

        public GameState(int highScore)
        {
            HighScore = highScore;
            Reset();
        }

        public void Reset()
        {
            Score = 0;
            Level = 1;
            Speed = StartSpeed;
            IsNewHighScore = false;
            Status = GameStatus.Ready;
        }

        /// <summary>Skoru bir artırır. Seviye atlandıysa true döner.</summary>
        public bool AddPoint()
        {
            Score++;
            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewHighScore = true;
            }

            if (Score % PointsPerLevel == 0)
            {
                Level++;
                Speed = System.Math.Min(Speed + SpeedStep, MaxSpeed);
                return true;
            }
            return false;
        }
    }
}
