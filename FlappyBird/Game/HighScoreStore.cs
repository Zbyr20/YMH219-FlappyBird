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
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-FlappyBird");
            _filePath = Path.Combine(folder, "highscore.txt");
        }

        public string FilePath
        {
            get { return _filePath; }
        }

        public int Load()
        {
            try
            {
                if (!File.Exists(_filePath)) return 0;
                int value;
                return int.TryParse(File.ReadAllText(_filePath).Trim(), out value) ? value : 0;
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
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
    }
}
