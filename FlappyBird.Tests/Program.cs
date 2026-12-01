using System;
using System.Collections.Generic;
using System.IO;
using FlappyBird.Game;

namespace FlappyBird.Tests
{
    /// <summary>
    /// Mini test çalıştırıcı: her test bir metot; hata fırlatırsa FAILED sayılır.
    /// Çıkış kodu: tüm testler geçerse 0, aksi halde 1 (CI için).
    /// </summary>
    internal static class Program
    {
        private static int _passed, _failed;

        private static int Main()
        {
            // --- PipeLayout: geniş ekranda boruların "birden belirmesi"
            Run("484 px (%100) genişlikte 3 boru yeterli", RequiredCount_100Percent_IsThree);
            Run("605 px (%125) genişlikte 3 boru yeterli", RequiredCount_125Percent_IsThree);
            Run("726 px (%150) genişlikte en az 4 boru gerekir", RequiredCount_150Percent_IsFour);
            Run("968 px (%200) genişlikte en az 5 boru gerekir", RequiredCount_200Percent_IsFive);
            Run("Minimum değerin altına inilmez", RequiredCount_NeverBelowMinimum);
            Run("Aralık 0 ise hata verir", RequiredCount_ZeroSpacing_Throws);
            Run("NextPipeX normalde en sağdakinin 'spacing' arkası", NextPipeX_NormalCase);
            Run("NextPipeX görünen alanın içine düşmez", NextPipeX_NeverInsideView);
            Run("ESKİ yerleşim %150'de boruyu ekranın içinde gösterir (hatanın kanıtı)", OldLayout_At150Percent_PopsInsideView);
            foreach (int w in new[] { 300, 484, 605, 726, 968, 1200 })
            {
                int width = w;
                Run("YENİ yerleşim " + w + " px: geri dönüştürülen boru hep ekran dışında", () => NewLayout_NeverPopsInsideView(width));
                Run("YENİ yerleşim " + w + " px: borular arası mesafe hep eşit", () => NewLayout_KeepsEqualSpacing(width));
            }

            // --- HighScoreStore: rekorun kaybolmaması
            Run("Dosya yoksa Load 0 döner", Load_MissingFile_ReturnsZero);
            Run("Bozuk içerik 0 sayılır", Load_GarbageContent_ReturnsZero);
            Run("Negatif sayı rekor sayılmaz", Load_NegativeNumber_ReturnsZero);
            Run("Save + Load aynı değeri verir", SaveThenLoad_RoundTrips);
            Run("SaveIfHigher: daha büyük skor kaydedilir", SaveIfHigher_Higher_Writes);
            Run("SaveIfHigher: eşit/küçük skor dosyaya dokunmaz", SaveIfHigher_NotHigher_DoesNotWrite);
            Run("Oyun ortasında R: kırılan rekor yeni oyuna geçmeden kaydedilir", MidGameRestart_RecordIsKept);
            Run("Oyun ortasında R (ESKİ davranış): rekor kaybolurdu (hatanın kanıtı)", MidGameRestart_OldBehaviour_LosesRecord);
            Run("Kilitli dosya: okunamayan rekorun üzerine yazılmaz", LockedFile_IsNotOverwritten);
            Run("Kilit kalkınca kayıt yeniden çalışır", LockedFile_ThenUnlocked_Saves);

            // --- GameState
            Run("Her 5 puanda seviye ve hız artar", GameState_LevelsUpEveryFivePoints);
            Run("Hız MaxSpeed'i geçmez", GameState_SpeedIsCapped);
            Run("Rekor kırılınca IsNewHighScore true", GameState_NewHighScoreFlag);

            Console.WriteLine();
            Console.WriteLine(_passed + " passed, " + _failed + " failed");
            return _failed == 0 ? 0 : 1;
        }

        // ================================================================ PipeLayout

        private const float Spacing = 230;   // GameEngine.PipeSpacing ile aynı
        private const int MinPipes = 3;      // GameEngine.MinPipeCount ile aynı

        private static void RequiredCount_100Percent_IsThree() { Equal(3, PipeLayout.RequiredPipeCount(484, Spacing, MinPipes)); }
        private static void RequiredCount_125Percent_IsThree() { Equal(3, PipeLayout.RequiredPipeCount(605, Spacing, MinPipes)); }
        private static void RequiredCount_150Percent_IsFour() { Equal(4, PipeLayout.RequiredPipeCount(726, Spacing, MinPipes)); }
        private static void RequiredCount_200Percent_IsFive() { Equal(5, PipeLayout.RequiredPipeCount(968, Spacing, MinPipes)); }
        private static void RequiredCount_NeverBelowMinimum() { Equal(3, PipeLayout.RequiredPipeCount(100, Spacing, MinPipes)); }

        private static void RequiredCount_ZeroSpacing_Throws()
        {
            Throws<ArgumentOutOfRangeException>(() => PipeLayout.RequiredPipeCount(484, 0, MinPipes));
        }

        private static void NextPipeX_NormalCase() { Equal(620f, PipeLayout.NextPipeX(390, Spacing, 484)); }
        private static void NextPipeX_NeverInsideView() { Equal(726f, PipeLayout.NextPipeX(390, Spacing, 726)); }

        /// <summary>
        /// GameEngine.Update + RecycleOffscreenPipes döngüsünün Graphics'siz kopyası.
        /// Her geri dönüştürmede borunun yeni X'ini ve en sağdaki komşusuna mesafesini kaydeder.
        /// </summary>
        private static List<Tuple<float, float>> Simulate(float width, int pipeCount, Func<float, float> nextX)
        {
            var xs = new List<float>();
            for (int i = 0; i < pipeCount; i++) xs.Add(width + 100 + i * Spacing);

            var recycled = new List<Tuple<float, float>>();
            float speed = GameState.StartSpeed;
            for (int frame = 0; frame < 5000; frame++)
            {
                if (frame % 300 == 0) speed = Math.Min(speed + GameState.SpeedStep, GameState.MaxSpeed);
                for (int i = 0; i < xs.Count; i++) xs[i] -= speed;

                int last = 0;
                for (int i = 1; i < xs.Count; i++) if (xs[i] > xs[last]) last = i;
                for (int i = 0; i < xs.Count; i++)
                {
                    if (xs[i] + PipeLayout.PipeWidth < 0)
                    {
                        float newX = nextX(xs[last]);
                        recycled.Add(Tuple.Create(newX, newX - xs[last]));
                        xs[i] = newX;
                        last = i;
                    }
                }
            }
            True(recycled.Count > 10, "simülasyonda yeterince boru geri dönüştürülmeli");
            return recycled;
        }

        private static void OldLayout_At150Percent_PopsInsideView()
        {
            const float width = 726;   // 484 px'lik panel, Windows %150 ölçeklemede
            var r = Simulate(width, 3, lastX => lastX + Spacing);
            bool poppedInside = r.Exists(t => t.Item1 < width);
            True(poppedInside, "eski kodda boru görünen alanın içinde belirmeliydi");
        }

        private static void NewLayout_NeverPopsInsideView(float width)
        {
            int count = PipeLayout.RequiredPipeCount(width, Spacing, MinPipes);
            var r = Simulate(width, count, lastX => PipeLayout.NextPipeX(lastX, Spacing, width));
            foreach (var t in r)
                True(t.Item1 >= width, "boru x=" + t.Item1 + " ekranın (" + width + ") içinde belirdi");
        }

        private static void NewLayout_KeepsEqualSpacing(float width)
        {
            // Boru sayısı doğru hesaplandığında NextPipeX'teki güvenlik sınırı hiç devreye girmemeli:
            // mesafe her zaman tam 'Spacing' kalır, oyun dengesi bozulmaz.
            int count = PipeLayout.RequiredPipeCount(width, Spacing, MinPipes);
            var r = Simulate(width, count, lastX => PipeLayout.NextPipeX(lastX, Spacing, width));
            foreach (var t in r)
                True(Math.Abs(t.Item2 - Spacing) < 0.001f, "mesafe " + t.Item2 + " (beklenen " + Spacing + ")");
        }

        // ================================================================ HighScoreStore

        private static string TempFile()
        {
            string dir = Path.Combine(Path.GetTempPath(), "flappy-tests-" + Guid.NewGuid().ToString("N"));
            return Path.Combine(dir, "highscore.txt");   // klasör yok: Save oluşturmalı
        }

        private static void Load_MissingFile_ReturnsZero()
        {
            var store = new HighScoreStore(TempFile());
            Equal(0, store.Load());
            False(store.LoadFailed, "olmayan dosya hata sayılmamalı");
        }

        private static void Load_GarbageContent_ReturnsZero()
        {
            string path = TempFile();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "abc");
            Equal(0, new HighScoreStore(path).Load());
        }

        private static void Load_NegativeNumber_ReturnsZero()
        {
            string path = TempFile();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "-50");
            Equal(0, new HighScoreStore(path).Load());
        }

        private static void SaveThenLoad_RoundTrips()
        {
            string path = TempFile();
            True(new HighScoreStore(path).Save(42), "Save true dönmeli");
            Equal(42, new HighScoreStore(path).Load());
        }

        private static void SaveIfHigher_Higher_Writes()
        {
            string path = TempFile();
            var store = new HighScoreStore(path);
            store.Load();
            True(store.SaveIfHigher(7), "kayıt başarılı olmalı");
            Equal("7", File.ReadAllText(path));
            Equal(7, store.SavedScore);
        }

        private static void SaveIfHigher_NotHigher_DoesNotWrite()
        {
            string path = TempFile();
            new HighScoreStore(path).Save(10);
            var store = new HighScoreStore(path);
            store.Load();
            DateTime before = File.GetLastWriteTimeUtc(path);
            File.SetLastWriteTimeUtc(path, before.AddHours(-1));
            True(store.SaveIfHigher(10), "eşit skor: true");
            True(store.SaveIfHigher(3), "küçük skor: true");
            Equal(before.AddHours(-1), File.GetLastWriteTimeUtc(path));
            Equal("10", File.ReadAllText(path));
        }

        /// <summary>MainForm.StartNewGame'in yeni sırası: SaveHighScore() → _engine.Reset().</summary>
        private static void MidGameRestart_RecordIsKept()
        {
            string path = TempFile();
            new HighScoreStore(path).Save(3);

            var store = new HighScoreStore(path);
            var state = new GameState(store.Load());
            state.Status = GameStatus.Running;
            for (int i = 0; i < 8; i++) state.AddPoint();   // rekor 3 → 8, oyun hâlâ sürüyor

            store.SaveIfHigher(state.HighScore);   // R tuşu: önce kaydet
            state.Reset();

            Equal(8, new HighScoreStore(path).Load());
        }

        /// <summary>
        /// Eski kod rekoru yalnızca GameOver olayında ve IsNewHighScore true ise kaydediyordu.
        /// R'ye basınca Reset() IsNewHighScore'u sıfırlar; sonraki oyun 8'i geçmezse 8 hiç yazılmaz.
        /// </summary>
        private static void MidGameRestart_OldBehaviour_LosesRecord()
        {
            string path = TempFile();
            new HighScoreStore(path).Save(3);

            var store = new HighScoreStore(path);
            var state = new GameState(store.Load());
            state.Status = GameStatus.Running;
            for (int i = 0; i < 8; i++) state.AddPoint();
            state.Reset();                            // R: kaydetmeden sıfırla (eski davranış)

            state.Status = GameStatus.Running;
            state.AddPoint();                         // ikinci oyun 1 puanla biter
            state.Status = GameStatus.GameOver;
            if (state.IsNewHighScore) store.Save(state.HighScore);   // eski Engine_GameOver

            Equal(3, new HighScoreStore(path).Load());   // 8 kayboldu
        }

        private static void LockedFile_IsNotOverwritten()
        {
            string path = TempFile();
            new HighScoreStore(path).Save(100);

            var store = new HighScoreStore(path);
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Equal(0, store.Load());
                True(store.LoadFailed, "kilitli dosya LoadFailed olmalı");
                False(store.SaveIfHigher(5), "okunamayan dosyaya yazılmamalı");
            }
            Equal("100", File.ReadAllText(path));
        }

        private static void LockedFile_ThenUnlocked_Saves()
        {
            string path = TempFile();
            new HighScoreStore(path).Save(4);

            var store = new HighScoreStore(path);
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                store.Load();
            True(store.LoadFailed, "ilk okuma başarısız olmalı");

            True(store.SaveIfHigher(3), "kilit kalktı, 3 < 4: yazmaya gerek yok");
            Equal("4", File.ReadAllText(path));
            True(store.SaveIfHigher(9), "9 > 4: kaydedilmeli");
            Equal("9", File.ReadAllText(path));
        }

        // ================================================================ GameState

        private static void GameState_LevelsUpEveryFivePoints()
        {
            var s = new GameState(0);
            for (int i = 1; i <= 4; i++) False(s.AddPoint(), "puan " + i + " seviye atlatmamalı");
            True(s.AddPoint(), "5. puan seviye atlatmalı");
            Equal(2, s.Level);
            Equal(GameState.StartSpeed + GameState.SpeedStep, s.Speed);
        }

        private static void GameState_SpeedIsCapped()
        {
            var s = new GameState(0);
            for (int i = 0; i < 500; i++) s.AddPoint();
            Equal(GameState.MaxSpeed, s.Speed);
        }

        private static void GameState_NewHighScoreFlag()
        {
            var s = new GameState(2);
            s.AddPoint(); s.AddPoint();
            False(s.IsNewHighScore, "eşitlemek rekor değil");
            s.AddPoint();
            True(s.IsNewHighScore, "3 > 2 rekor");
            Equal(3, s.HighScore);
        }

        // ================================================================ mini assert

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("  ok    " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("  FAIL  " + name + "\n        " + ex.Message);
            }
        }

        private static void True(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void False(bool condition, string message) { True(!condition, message); }

        private static void Equal<T>(T expected, T actual)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception("beklenen <" + expected + ">, gelen <" + actual + ">");
        }

        private static void Throws<TException>(Action action) where TException : Exception
        {
            try { action(); }
            catch (TException) { return; }
            throw new Exception(typeof(TException).Name + " bekleniyordu");
        }
    }
}
