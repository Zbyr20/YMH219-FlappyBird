using System;
using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Yer çekimi her adımda dikey hızı artırır,
    /// Flap() ise kuşa yukarı doğru anlık bir hız verir.
    /// </summary>
    public class Bird : GameObject
    {
        public const float Gravity = 0.45f;       // her adımda eklenen aşağı yönlü ivme
        public const float FlapStrength = -7.5f;  // kanat çırpınca verilen yukarı hız
        public const float MaxFallSpeed = 10f;    // düşüş hızının üst sınırı

        private readonly float _startX;
        private readonly float _startY;

        public float VelocityY { get; private set; }

        public Bird(float startX, float startY)
        {
            _startX = startX;
            _startY = startY;
            Width = 34;
            Height = 26;
            Reset();
        }

        public void Reset()
        {
            X = _startX;
            Y = _startY;
            VelocityY = 0;
        }

        public void Flap()
        {
            VelocityY = FlapStrength;
        }

        /// <summary>Kuş ekranın üst kenarına çarptığında yukarı hızını sıfırlar.</summary>
        public void HitCeiling()
        {
            Y = 0;
            VelocityY = 0;
        }

        public override void Update()
        {
            VelocityY = Math.Min(VelocityY + Gravity, MaxFallSpeed);
            Y += VelocityY;
        }

        /// <summary>Çarpışma için kenarları biraz içeri çekilmiş dikdörtgen (daha adil hissettirir).</summary>
        public RectangleF HitBox
        {
            get
            {
                RectangleF r = Bounds;
                r.Inflate(-3, -3);
                return r;
            }
        }

        public override void Draw(Graphics g)
        {
            // Kuşu hızına göre hafifçe döndür: yükselirken burun yukarı, düşerken aşağı.
            float angle = Math.Max(-25f, Math.Min(VelocityY * 4f, 70f));
            var state = g.Save();
            g.TranslateTransform(X + Width / 2, Y + Height / 2);
            g.RotateTransform(angle);

            var body = new RectangleF(-Width / 2, -Height / 2, Width, Height);
            using (var bodyBrush = new SolidBrush(Color.Gold))
            using (var outline = new Pen(Color.FromArgb(120, 80, 0), 2))
            {
                g.FillEllipse(bodyBrush, body);
                g.DrawEllipse(outline, body);
            }

            // Kanat
            using (var wing = new SolidBrush(Color.FromArgb(255, 240, 180)))
                g.FillEllipse(wing, -Width / 2 + 3, -2, 14, 9);

            // Göz
            g.FillEllipse(Brushes.White, 4, -Height / 2 + 3, 10, 10);
            g.FillEllipse(Brushes.Black, 9, -Height / 2 + 6, 4, 4);

            // Gaga
            PointF[] beak =
            {
                new PointF(Width / 2 - 4, -2),
                new PointF(Width / 2 + 8, 2),
                new PointF(Width / 2 - 4, 6)
            };
            g.FillPolygon(Brushes.OrangeRed, beak);

            g.Restore(state);
        }
    }
}
