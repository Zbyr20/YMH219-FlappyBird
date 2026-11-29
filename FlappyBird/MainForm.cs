using System;
using System.Diagnostics;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using FlappyBird.Game;

namespace FlappyBird
{
    public partial class MainForm : Form
    {
        private readonly HighScoreStore _highScoreStore = new HighScoreStore();
        private GameEngine _engine;

        // Gerçek zamanı ölçen kronometre + sabit adımlı saat (bkz. Game/FixedStepClock.cs)
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private readonly FixedStepClock _clock = new FixedStepClock(GameEngine.StepMs);
        private readonly TickRateMeter _tickMeter = new TickRateMeter();
        private double _lastTickMs;
        private bool _showDebug;   // F3 ile açılıp kapanır

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _engine = new GameEngine(gamePanel.ClientSize.Width, gamePanel.ClientSize.Height, _highScoreStore.Load());
            _engine.PointScored += Engine_PointScored;
            _engine.LevelUp += Engine_LevelUp;
            _engine.GameOver += Engine_GameOver;

            UpdateStatusLabels();
            // Oyunun hızını artık Interval değil FixedStepClock belirler; Interval sadece ne sıklıkla
            // kontrol edileceğidir. 10 ms (WinForms'un alt sınırı) ile Timer, Windows'un izin verdiği
            // en sık aralıkta (~15,6 ms) tetiklenir ve 20 ms'lik adımlar karelere daha düzgün dağılır.
            gameTimer.Interval = 10;
            _stopwatch.Start();
            _lastTickMs = 0;
            gameTimer.Start();
        }

        // ---------------------------------------------------------------- oyun döngüsü

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Timer'ın Interval'ine güvenme: son Tick'ten bu yana gerçekten geçen süreyi ölç.
            double now = _stopwatch.Elapsed.TotalMilliseconds;
            double elapsed = now - _lastTickMs;
            _lastTickMs = now;
            _tickMeter.Add(elapsed);

            // Geçen süre kadar sabit 20 ms'lik adım çalıştır (0, 1 veya birkaç adım olabilir).
            int steps = _clock.Advance(elapsed);
            for (int i = 0; i < steps; i++)
                _engine.Update();

            if (steps == 0 && !_showDebug) return;   // hiçbir şey değişmedi, yeniden çizmeye gerek yok

            gamePanel.Invalidate();   // paneli yeniden çizdir -> GamePanel_Paint çalışır
            UpdateStatusLabels();
        }

        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            if (_engine == null) return;
            _engine.Draw(e.Graphics);
            if (_showDebug) DrawDebugInfo(e.Graphics);
        }

        /// <summary>F3: Timer'ın gerçekte kaç ms'de bir tetiklendiğini gösterir.</summary>
        private void DrawDebugInfo(Graphics g)
        {
            string text = string.Format("Tick: {0:0.0} ms ({1:0} /sn)\nFizik adımı: {2:0} ms ({3:0} /sn)",
                _tickMeter.AverageMs, _tickMeter.PerSecond, GameEngine.StepMs, 1000.0 / GameEngine.StepMs);
            using (var font = new Font("Consolas", 9f))
            using (var back = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                SizeF size = g.MeasureString(text, font);
                g.FillRectangle(back, 4, 4, size.Width + 8, size.Height + 6);
                g.DrawString(text, font, Brushes.White, 8, 7);
            }
        }

        private void GamePanel_Resize(object sender, EventArgs e)
        {
            if (_engine == null) return;
            _engine.Resize(gamePanel.ClientSize.Width, gamePanel.ClientSize.Height);
            if (_engine.State.Status == GameStatus.Ready) _engine.Reset();
        }

        // ---------------------------------------------------------------- klavye

        /// <summary>
        /// Space tuşu normalde odaktaki butona "tıklama" yapar. Bunu engellemek için
        /// tuşları KeyDown yerine ProcessCmdKey içinde form seviyesinde yakalıyoruz.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_engine == null) return base.ProcessCmdKey(ref msg, keyData);

            switch (keyData)
            {
                case Keys.Space:
                case Keys.Up:
                case Keys.W:
                    _engine.Flap();
                    return true;
                case Keys.P:
                    _engine.TogglePause();
                    return true;
                case Keys.R:
                    StartNewGame();
                    return true;
                case Keys.F3:
                    _showDebug = !_showDebug;
                    gamePanel.Invalidate();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void GamePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) _engine.Flap();
        }

        // ---------------------------------------------------------------- butonlar

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            _engine.TogglePause();
            gamePanel.Focus();
        }

        private void StartNewGame()
        {
            // Oyun ortasında R'ye basıldıysa kırılan rekor da kaybolmasın.
            SaveHighScore();
            _engine.Reset();
            _clock.Reset();
            gamePanel.Focus();
            UpdateStatusLabels();
        }

        // ---------------------------------------------------------------- olaylar

        private void Engine_PointScored(object sender, EventArgs e)
        {
            // skor etiketi zaten her karede güncelleniyor
        }

        private void Engine_LevelUp(object sender, EventArgs e)
        {
            if (chkSound.Checked) SystemSounds.Asterisk.Play();
        }

        private void Engine_GameOver(object sender, EventArgs e)
        {
            if (chkSound.Checked) SystemSounds.Hand.Play();

            SaveHighScore();
        }

        /// <summary>Rekor dosyadakinden yüksekse kaydeder; başarısız olursa durum çubuğunda uyarır.</summary>
        private void SaveHighScore()
        {
            if (!_highScoreStore.SaveIfHigher(_engine.State.HighScore))
                lblInfo.Text = "Uyarı: rekor dosyaya kaydedilemedi.";
        }

        private void UpdateStatusLabels()
        {
            GameState s = _engine.State;
            lblScore.Text = "Skor: " + s.Score;
            lblHighScore.Text = "Rekor: " + s.HighScore;
            lblLevel.Text = "Seviye: " + s.Level;
            lblSpeed.Text = "Hız: " + s.Speed.ToString("0.0");
            btnPause.Text = s.Status == GameStatus.Paused ? "Devam (P)" : "Duraklat (P)";
            btnPause.Enabled = s.Status == GameStatus.Running || s.Status == GameStatus.Paused;

            if (s.Status != GameStatus.GameOver || !lblInfo.Text.StartsWith("Uyarı"))
                lblInfo.Text = StatusText(s.Status);
        }

        private static string StatusText(GameStatus status)
        {
            switch (status)
            {
                case GameStatus.Ready: return "Durum: Hazır";
                case GameStatus.Running: return "Durum: Oynanıyor";
                case GameStatus.Paused: return "Durum: Duraklatıldı";
                default: return "Durum: Oyun Bitti";
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            gameTimer.Stop();
            if (_engine != null) _highScoreStore.SaveIfHigher(_engine.State.HighScore);
        }
    }
}
