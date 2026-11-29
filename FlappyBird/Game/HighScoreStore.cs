using System;
using System.IO;

namespace FlappyBird.Game
{
    /// <summary>
    /// En yüksek skoru kullanıcının AppData klasöründeki bir metin dosyasında saklar.
    /// Dosya bozuk ya da erişilemez olsa bile oyun çökmemeli; bu yüzden hatalar yakalanır.
    /// </summary>
    public class HighScoreStore
    {
        private readonly string _filePath;

        public HighScoreStore()
            : this(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-FlappyBird", "highscore.txt"))
        {
        }

        /// <summary>Belirli bir dosya yolu ile (testlerde geçici klasör kullanmak için).</summary>
        public HighScoreStore(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>Dosyada şu an kayıtlı olduğu bilinen skor (Load/Save sonrası güncellenir).</summary>
        public int SavedScore { get; private set; }

        public string FilePath
        {
            get { return _filePath; }
        }

        public int Load()
        {
            try
            {
                int value;
                if (!File.Exists(_filePath) || !int.TryParse(File.ReadAllText(_filePath).Trim(), out value) || value < 0)
                    value = 0;
                SavedScore = value;
                return value;
            }
            catch (IOException) { return 0; }
            catch (UnauthorizedAccessException) { return 0; }
        }

        /// <summary>Skoru kaydeder; başarısız olursa false döner.</summary>
        public bool Save(int score)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
                File.WriteAllText(_filePath, score.ToString());
                SavedScore = score;
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        /// <summary>
        /// Skor dosyadakinden yüksekse kaydeder. Yazılacak bir şey yoksa ya da yazma
        /// başarılıysa true, yazma başarısızsa false döner.
        /// Oyun bitince, yeni oyuna geçerken ve pencere kapanırken çağrılır; böylece
        /// oyun ortasında R'ye basılsa ya da pencere kapatılsa bile rekor kaybolmaz.
        /// </summary>
        public bool SaveIfHigher(int score)
        {
            if (score <= SavedScore) return true;
            return Save(score);
        }
    }
}
