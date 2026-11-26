using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Ekranda konumu ve boyutu olan tüm oyun nesnelerinin ortak atası.
    /// Kuş ve borular bu sınıftan türer; her biri kendi Update/Draw davranışını yazar (polimorfizm).
    /// </summary>
    public abstract class GameObject
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; protected set; }
        public float Height { get; protected set; }

        public RectangleF Bounds
        {
            get { return new RectangleF(X, Y, Width, Height); }
        }

        /// <summary>Her timer adımında nesnenin durumunu günceller.</summary>
        public abstract void Update();

        /// <summary>Nesneyi verilen Graphics yüzeyine çizer.</summary>
        public abstract void Draw(Graphics g);
    }
}
