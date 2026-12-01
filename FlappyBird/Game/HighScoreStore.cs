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

        /// <summary>Testlerde geçici bir dosya kullanmak için.</summary>
        public HighScoreStore(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>Diskte olduğu bilinen en son rekor (Load veya başarılı Save sonrası).</summary>
        public int SavedScore { get; private set; }

        /// <summary>
        /// Dosya var ama okunamadıysa (kilitli, izin yok) true. Bu durumda diskteki gerçek
        /// rekoru bilmiyoruz; SaveIfHigher küçük bir skorla onun üzerine yazmaz.
        /// </summary>
        public bool LoadFailed { get; private set; }

        public string FilePath
        {
            get { return _filePath; }
        }

        public int Load()
        {
            LoadFailed = false;
            try
            {
                if (!File.Exists(_filePath)) return SavedScore = 0;
                int value;
                // Elle düzenlenmiş/bozuk dosyada negatif sayı rekor olmasın.
                SavedScore = int.TryParse(File.ReadAllText(_filePath).Trim(), out value) && value > 0 ? value : 0;
                return SavedScore;
            }
            catch (IOException) { LoadFailed = true; return 0; }
            catch (UnauthorizedAccessException) { LoadFailed = true; return 0; }
        }

        /// <summary>Skoru kaydeder; başarısız olursa false döner.</summary>
        public bool Save(int score)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
                File.WriteAllText(_filePath, score.ToString());
                SavedScore = score;
                LoadFailed = false;
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        /// <summary>
        /// Skor diskteki rekordan büyükse kaydeder. Oyun bitince, yeni oyuna geçerken
        /// ve pencere kapanırken çağrılır; böylece oyun ortasında R'ye basmak veya
        /// pencereyi kapatmak kırılan rekoru kaybettirmez.
        /// Kaydetmeye gerek yoksa veya kayıt başarılıysa true; yazma başarısızsa ya da
        /// dosya hâlâ okunamıyorsa false döner.
        /// </summary>
        public bool SaveIfHigher(int score)
        {
            if (score <= SavedScore) return true;

            if (LoadFailed)
            {
                // Okuyamadığın dosyanın üzerine yazma: içinde daha büyük bir rekor olabilir.
                // Kilit geçici olabilir (OneDrive, antivirüs), o yüzden bir kez daha okumayı dene.
                Load();
                if (LoadFailed) return false;
                if (score <= SavedScore) return true;
            }
            return Save(score);
        }
    }
}
