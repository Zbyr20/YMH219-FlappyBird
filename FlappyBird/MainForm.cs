using System;
using System.Media;
using System.Windows.Forms;
using FlappyBird.Game;

namespace FlappyBird
{
    public partial class MainForm : Form
    {
        private readonly HighScoreStore _highScoreStore = new HighScoreStore();
        private GameEngine _engine;

        public MainForm()
        {
            InitializeComponent();
            // Pencere odağı kaybedince (Alt+Tab, bildirime tıklama) oyunu otomatik duraklat.
            Deactivate += MainForm_Deactivate;
        }

        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            if (_engine != null && _engine.State.Status == GameStatus.Running)
            {
                _engine.TogglePause();
                gamePanel.Invalidate();
                UpdateStatusLabels();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _engine = new GameEngine(gamePanel.ClientSize.Width, gamePanel.ClientSize.Height, _highScoreStore.Load());
            _engine.PointScored += Engine_PointScored;
            _engine.LevelUp += Engine_LevelUp;
            _engine.GameOver += Engine_GameOver;

            UpdateStatusLabels();
            gameTimer.Start();
        }

        // ---------------------------------------------------------------- oyun döngüsü

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            _engine.Update();
            gamePanel.Invalidate();   // paneli yeniden çizdir -> GamePanel_Paint çalışır
            UpdateStatusLabels();
        }

        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            if (_engine != null) _engine.Draw(e.Graphics);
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
            // Oyun ortasında R'ye basılırsa bu oyunda kırılan rekor kaybolmasın.
            SaveHighScore();
            _engine.Reset();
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

        /// <summary>Bellekteki rekor diskteki rekordan büyükse dosyaya yazar.</summary>
        private void SaveHighScore()
        {
            if (_engine != null && !_highScoreStore.SaveIfHigher(_engine.State.HighScore))
            {
                lblInfo.Text = "Uyarı: rekor dosyaya kaydedilemedi.";
            }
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
            SaveHighScore();   // oyun ortasında pencere kapatılırsa da rekor kalsın
        }
    }
}
