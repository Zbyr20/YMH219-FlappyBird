using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird.Game
{
    /// <summary>
    /// Üst ve alt borudan oluşan bir engel. Ortada kuşun geçebileceği bir boşluk (gap) vardır.
    /// Sağdan sola hareket eder; ekrandan çıkınca oyun motoru tarafından yeniden konumlandırılır.
    /// </summary>
    public class PipePair : GameObject
    {
        private readonly float _groundY;

        public float GapY { get; private set; }     // boşluğun üst kenarı
        public float GapSize { get; private set; }  // boşluğun yüksekliği
        public float Speed { get; set; }            // her adımda sola kayma miktarı
        public bool Passed { get; set; }            // kuş bu engeli geçti mi? (skor için)

        public PipePair(float x, float gapY, float gapSize, float groundY, float speed)
        {
            Width = PipeLayout.PipeWidth;
            _groundY = groundY;
            Height = groundY;
            Speed = speed;
            Reposition(x, gapY, gapSize);
        }

        public RectangleF TopRect
        {
            get { return new RectangleF(X, 0, Width, GapY); }
        }

        public RectangleF BottomRect
        {
            get { return new RectangleF(X, GapY + GapSize, Width, _groundY - (GapY + GapSize)); }
        }

        public bool IsOffScreen
        {
            get { return X + Width < 0; }
        }

        /// <summary>Engeli yeni bir konuma taşır ve "geçildi" bilgisini sıfırlar.</summary>
        public void Reposition(float x, float gapY, float gapSize)
        {
            X = x;
            GapY = gapY;
            GapSize = gapSize;
            Passed = false;
        }

        public bool CollidesWith(RectangleF other)
        {
            return TopRect.IntersectsWith(other) || BottomRect.IntersectsWith(other);
        }

        public override void Update()
        {
            X -= Speed;
        }

        public override void Draw(Graphics g)
        {
            DrawPipe(g, TopRect, true);
            DrawPipe(g, BottomRect, false);
        }

        private static void DrawPipe(Graphics g, RectangleF r, bool isTop)
        {
            if (r.Height <= 0) return;

            using (var brush = new LinearGradientBrush(r, Color.FromArgb(90, 190, 60), Color.FromArgb(40, 120, 30), LinearGradientMode.Horizontal))
            using (var pen = new Pen(Color.FromArgb(30, 80, 20), 2))
            {
                g.FillRectangle(brush, r);
                g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);

                // Borunun ağız kısmı (biraz daha geniş bir kapak)
                const float capH = 22;
                var cap = isTop
                    ? new RectangleF(r.X - 5, r.Bottom - capH, r.Width + 10, capH)
                    : new RectangleF(r.X - 5, r.Y, r.Width + 10, capH);
                g.FillRectangle(brush, cap);
                g.DrawRectangle(pen, cap.X, cap.Y, cap.Width, cap.Height);
            }
        }
    }
}
