using System;

namespace FlappyBird.Game
{
    /// <summary>
    /// Engellerin yatay yerleşimi için saf hesaplar (çizim yok, Graphics yok).
    /// Ayrı bir sınıfta olduğu için Windows Forms olmadan da test edilebilir.
    /// </summary>
    public static class PipeLayout
    {
        /// <summary>Bir boru çiftinin genişliği.</summary>
        public const float PipeWidth = 70;

        /// <summary>
        /// Ekranda kesintisiz akış için gereken engel sayısı.
        ///
        /// Bir engel sol kenardan çıktığında (X &lt; -PipeWidth) en sağdaki engelin
        /// <paramref name="spacing"/> kadar arkasına taşınır. O anda yeni konum yaklaşık
        /// <c>-PipeWidth + adet * spacing</c> olur. Bu değer ekran genişliğinden küçükse
        /// engel oyuncunun gözü önünde "birden belirir". Bu yüzden
        /// <c>adet * spacing &gt;= genişlik + PipeWidth</c> olmalıdır.
        ///
        /// Örnek: 484 px genişlikte 3 engel yeter; Windows %150 ölçeklemede form
        /// 726 px olur ve 4 engel gerekir.
        /// </summary>
        public static int RequiredPipeCount(float viewWidth, float spacing, int minimum)
        {
            if (spacing <= 0) throw new ArgumentOutOfRangeException("spacing");
            int needed = (int)Math.Ceiling((viewWidth + PipeWidth) / spacing);
            return Math.Max(minimum, needed);
        }

        /// <summary>
        /// Ekrandan çıkan engelin yeni X konumu: en sağdaki engelin arkası,
        /// ama hiçbir zaman görünen alanın içi değil (ek güvenlik).
        /// </summary>
        public static float NextPipeX(float rightmostX, float spacing, float viewWidth)
        {
            return Math.Max(rightmostX + spacing, viewWidth);
        }
    }
}
