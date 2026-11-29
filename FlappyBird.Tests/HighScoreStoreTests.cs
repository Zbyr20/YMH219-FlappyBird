using System;
using System.IO;
using FlappyBird.Game;

namespace FlappyBird.Tests
{
    /// <summary>Rekor dosyası: okuma, yazma, bozuk dosya ve kaybolan rekor hatası.</summary>
    public static class HighScoreStoreTests
    {
        private static string TempFile()
        {
            string dir = Path.Combine(Path.GetTempPath(), "flappy-tests-" + Guid.NewGuid().ToString("N"));
            return Path.Combine(dir, "sub", "highscore.txt");   // klasör henüz yok
        }

        private static void Cleanup(string file)
        {
            string root = Path.GetDirectoryName(Path.GetDirectoryName(file));
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }

        public static void MissingFileLoadsZero()
        {
            string f = TempFile();
            var store = new HighScoreStore(f);
            Assert.Equal(0, store.Load(), "Load");
            Assert.Equal(0, store.SavedScore, "SavedScore");
        }

        public static void SaveCreatesFolderAndRoundTrips()
        {
            string f = TempFile();
            try
            {
                Assert.True(new HighScoreStore(f).Save(42), "Save");
                Assert.Equal(42, new HighScoreStore(f).Load(), "yeni nesneyle Load");
            }
            finally { Cleanup(f); }
        }

        public static void CorruptOrNegativeFileLoadsZero()
        {
            string f = TempFile();
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(f));
                File.WriteAllText(f, "çöp");
                Assert.Equal(0, new HighScoreStore(f).Load(), "bozuk içerik");
                File.WriteAllText(f, "-5");
                Assert.Equal(0, new HighScoreStore(f).Load(), "negatif");
                File.WriteAllText(f, " 17\r\n");
                Assert.Equal(17, new HighScoreStore(f).Load(), "boşluklu");
            }
            finally { Cleanup(f); }
        }

        public static void SaveIfHigherOnlyWritesImprovements()
        {
            string f = TempFile();
            try
            {
                var store = new HighScoreStore(f);
                store.Save(10);
                Assert.True(store.SaveIfHigher(8), "düşük skor: yazacak bir şey yok, true");
                Assert.Equal(10, new HighScoreStore(f).Load(), "dosya değişmemeli");
                Assert.True(store.SaveIfHigher(11), "yüksek skor yazılmalı");
                Assert.Equal(11, new HighScoreStore(f).Load(), "dosya");
            }
            finally { Cleanup(f); }
        }

        /// <summary>
        /// Hata senaryosu: rekor 10, oyuncu 12 yapar, oyun bitmeden R'ye basar; sonraki oyunda 5'te
        /// ölür ve pencereyi kapatır. Eski kodda 12 hiç kaydedilmiyordu (IsNewHighScore Reset'te
        /// silinmişti). Yeni akış: yeni oyunda / kapanışta SaveIfHigher(HighScore).
        /// </summary>
        public static void RecordSurvivesRestartMidGame()
        {
            string f = TempFile();
            try
            {
                new HighScoreStore(f).Save(10);

                var store = new HighScoreStore(f);
                var state = new GameState(store.Load());
                state.Status = GameStatus.Running;
                for (int i = 0; i < 12; i++) state.AddPoint();

                // R tuşu -> MainForm.StartNewGame(): önce kaydet, sonra sıfırla
                store.SaveIfHigher(state.HighScore);
                state.Reset();

                state.Status = GameStatus.Running;
                for (int i = 0; i < 5; i++) state.AddPoint();
                Assert.True(!state.IsNewHighScore, "ikinci oyun rekor değil");

                // Oyun bitti + pencere kapandı
                store.SaveIfHigher(state.HighScore);
                store.SaveIfHigher(state.HighScore);

                Assert.Equal(12, new HighScoreStore(f).Load(), "dosyadaki rekor");
            }
            finally { Cleanup(f); }
        }
    }
}
