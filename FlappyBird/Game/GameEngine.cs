using System;
using System.Collections.Generic;
using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyunun beyni: kuşu, engelleri ve oyun durumunu yönetir.
    /// Form sadece timer'ı çalıştırır, tuşları iletir ve Draw() çağırır;
    /// oyun kuralları tamamen bu sınıftadır.
    /// </summary>
    public class GameEngine
    {
        public const int PipeCount = 3;        // ekranda dönen engel sayısı (en az 2 isteniyor)
        public const float PipeSpacing = 230;  // engeller arası yatay mesafe
        public const float GroundHeight = 60;

        /// <summary>
        /// Bir Update() adımının temsil ettiği gerçek süre (ms). Bird ve PipePair'deki tüm hız ve
        /// ivme değerleri bu adıma göre ayarlıdır; form Update()'i FixedStepClock ile bu
        /// sıklıkta çağırır (saniyede 50 adım).
        /// </summary>
        public const double StepMs = 20;

        private readonly Random _random = new Random();
        private readonly List<PipePair> _pipes = new List<PipePair>();
        private float _groundOffset;           // zeminin kayma animasyonu için

        public int Width { get; private set; }
        public int Height { get; private set; }
        public float GroundY { get { return Height - GroundHeight; } }

        public Bird Bird { get; private set; }
        public GameState State { get; private set; }
        public IReadOnlyList<PipePair> Pipes { get { return _pipes; } }

        /// <summary>Kuş bir engeli geçtiğinde tetiklenir (ses vb. için).</summary>
        public event EventHandler PointScored;
        /// <summary>Seviye atlandığında tetiklenir.</summary>
        public event EventHandler LevelUp;
        /// <summary>Çarpışma olup oyun bittiğinde tetiklenir.</summary>
        public event EventHandler GameOver;

        public GameEngine(int width, int height, int highScore)
        {
            Width = width;
            Height = height;
            State = new GameState(highScore);
            Bird = new Bird(width * 0.25f, height * 0.4f);
            Reset();
        }

        /// <summary>Oyun alanının boyutu değişirse çağrılır.</summary>
        public void Resize(int width, int height)
        {
            Width = Math.Max(width, 300);
            Height = Math.Max(height, 300);
        }

        /// <summary>Yeni oyun: kuşu ve engelleri başlangıç konumuna alır.</summary>
        public void Reset()
        {
            State.Reset();
            Bird = new Bird(Width * 0.25f, Height * 0.4f);
            _pipes.Clear();
            float? previousGap = null;
            for (int i = 0; i < PipeCount; i++)
            {
                float x = Width + 100 + i * PipeSpacing;
                float gapY = RandomGapY(previousGap);
                _pipes.Add(new PipePair(x, gapY, CurrentGapSize(), GroundY, State.Speed));
                previousGap = gapY;
            }
        }

        /// <summary>Space / Yukarı ok basıldığında çağrılır.</summary>
        public void Flap()
        {
            if (State.Status == GameStatus.Ready)
                State.Status = GameStatus.Running;

            if (State.Status == GameStatus.Running)
                Bird.Flap();
        }

        public void TogglePause()
        {
            if (State.Status == GameStatus.Running) State.Status = GameStatus.Paused;
            else if (State.Status == GameStatus.Paused) State.Status = GameStatus.Running;
        }

        /// <summary>Oyun döngüsünün bir adımı. Timer her Tick'te bunu çağırır.</summary>
        public void Update()
        {
            if (State.Status != GameStatus.Running) return;

            Bird.Update();
            if (Bird.Y < 0) Bird.HitCeiling();   // tavan öldürmez, sadece engeller

            _groundOffset = (_groundOffset + State.Speed) % 40;

            foreach (PipePair pipe in _pipes)
            {
                pipe.Speed = State.Speed;
                pipe.Update();

                // Skor: kuş engelin sağ kenarını geçtiyse ve daha önce sayılmadıysa
                if (!pipe.Passed && pipe.X + pipe.Width < Bird.X)
                {
                    pipe.Passed = true;
                    bool leveledUp = State.AddPoint();
                    Raise(PointScored);
                    if (leveledUp) Raise(LevelUp);
                }
            }

            RecycleOffscreenPipes();
            CheckCollisions();
        }

        private void RecycleOffscreenPipes()
        {
            // En sağdaki engel: yeni engel onun arkasına, ona yakın bir yükseklikte eklenir.
            PipePair last = _pipes[0];
            foreach (PipePair p in _pipes) if (p.X > last.X) last = p;

            foreach (PipePair p in _pipes)
            {
                if (p.IsOffScreen)
                {
                    p.Reposition(last.X + PipeSpacing, RandomGapY(last.GapY), CurrentGapSize());
                    last = p;
                }
            }
        }

        private void CheckCollisions()
        {
            RectangleF hit = Bird.HitBox;
            bool crashed = hit.Bottom >= GroundY;   // zemine çarpma

            if (!crashed)
            {
                foreach (PipePair p in _pipes)
                {
                    if (p.CollidesWith(hit)) { crashed = true; break; }
                }
            }

            if (crashed)
            {
                State.Status = GameStatus.GameOver;
                Raise(GameOver);
            }
        }

        /// <summary>Seviye arttıkça boşluk biraz daralır (zorluk).</summary>
        private float CurrentGapSize()
        {
            return Math.Max(120f, 170f - (State.Level - 1) * 8f);
        }

        /// <summary>
        /// Rastgele boşluk yüksekliği. Bir önceki engelin boşluğundan en fazla MaxGapShift
        /// kadar uzaklaşır; böylece imkânsız geçişler oluşmaz.
        /// </summary>
        private float RandomGapY(float? previousGapY = null)
        {
            const int MaxGapShift = 160;
            int min = 50;
            int max = (int)(GroundY - CurrentGapSize() - 50);
            if (previousGapY.HasValue)
            {
                min = Math.Max(min, (int)previousGapY.Value - MaxGapShift);
                max = Math.Min(max, (int)previousGapY.Value + MaxGapShift);
            }
            if (max <= min) max = min + 1;
            return _random.Next(min, max);
        }

        private void Raise(EventHandler handler)
        {
            if (handler != null) handler(this, EventArgs.Empty);
        }

        // ------------------------------------------------------------------ çizim

        public void Draw(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (PipePair p in _pipes) p.Draw(g);
            DrawGround(g);
            Bird.Draw(g);

            // Büyük skor yazısı
            if (State.Status == GameStatus.Running || State.Status == GameStatus.Paused)
                DrawCenteredText(g, State.Score.ToString(), 36, Height * 0.12f, Color.White);

            switch (State.Status)
            {
                case GameStatus.Ready:
                    DrawOverlay(g, "FLAPPY BIRD", "Başlamak için SPACE veya ↑ tuşuna bas");
                    break;
                case GameStatus.Paused:
                    DrawOverlay(g, "DURAKLATILDI", "Devam etmek için P tuşuna bas");
                    break;
                case GameStatus.GameOver:
                    string info = "Skor: " + State.Score + "   En Yüksek: " + State.HighScore
                                  + (State.IsNewHighScore ? "   (YENİ REKOR!)" : "")
                                  + "\nYeniden başlamak için R veya 'Yeni Oyun'";
                    DrawOverlay(g, "GAME OVER", info);
                    break;
            }
        }

        private void DrawGround(Graphics g)
        {
            using (var dirt = new SolidBrush(Color.FromArgb(222, 200, 140)))
            using (var grass = new SolidBrush(Color.FromArgb(110, 200, 70)))
            using (var stripe = new SolidBrush(Color.FromArgb(200, 175, 115)))
            {
                g.FillRectangle(dirt, 0, GroundY, Width, GroundHeight);
                g.FillRectangle(grass, 0, GroundY, Width, 12);
                for (float x = -_groundOffset; x < Width; x += 40)
                    g.FillRectangle(stripe, x, GroundY + 20, 20, 8);
            }
        }

        private void DrawOverlay(Graphics g, string title, string subtitle)
        {
            using (var shade = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                g.FillRectangle(shade, 0, 0, Width, Height);

            DrawCenteredText(g, title, 32, Height * 0.33f, Color.White);
            DrawCenteredText(g, subtitle, 12, Height * 0.33f + 60, Color.WhiteSmoke);
        }

        private void DrawCenteredText(Graphics g, string text, float size, float y, Color color)
        {
            using (var font = new Font("Segoe UI", size, FontStyle.Bold))
            using (var brush = new SolidBrush(color))
            using (var shadow = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
            using (var fmt = new StringFormat { Alignment = StringAlignment.Center })
            {
                var rect = new RectangleF(0, y, Width, Height - y);
                var shadowRect = rect;
                shadowRect.Offset(2, 2);
                g.DrawString(text, font, shadow, shadowRect, fmt);
                g.DrawString(text, font, brush, rect, fmt);
            }
        }
    }
}
