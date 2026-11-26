using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FlappyBird
{
    /// <summary>
    /// Oyunun çizildiği panel. DoubleBuffered açık olduğu için her karede titreme olmaz.
    /// Gökyüzü arka planını kendisi çizer, oyun nesnelerini ise Paint olayında form çizer.
    /// </summary>
    public class GamePanel : Panel
    {
        public GamePanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0) return;

            using (var sky = new LinearGradientBrush(ClientRectangle,
                       Color.FromArgb(110, 200, 240), Color.FromArgb(200, 240, 255), LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(sky, ClientRectangle);
            }
        }
    }
}
