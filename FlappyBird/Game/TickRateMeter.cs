namespace FlappyBird.Game
{
    /// <summary>
    /// Son N Tick arasındaki gerçek süreleri tutar ve ortalamasını verir.
    /// F3 ile açılan hata ayıklama (debug) bilgisinde Timer'ın gerçekte kaç ms'de bir
    /// tetiklendiğini görmek için kullanılır.
    /// </summary>
    public class TickRateMeter
    {
        private readonly double[] _samples;
        private int _count;
        private int _next;
        private double _sum;

        public TickRateMeter(int sampleCount = 60)
        {
            _samples = new double[sampleCount < 1 ? 1 : sampleCount];
        }

        public void Add(double elapsedMs)
        {
            if (_count == _samples.Length) _sum -= _samples[_next];
            else _count++;

            _samples[_next] = elapsedMs;
            _sum += elapsedMs;
            _next = (_next + 1) % _samples.Length;
        }

        /// <summary>Ortalama Tick aralığı (ms); henüz örnek yoksa 0.</summary>
        public double AverageMs
        {
            get { return _count == 0 ? 0 : _sum / _count; }
        }

        /// <summary>Saniyedeki Tick sayısı; henüz örnek yoksa 0.</summary>
        public double PerSecond
        {
            get { double avg = AverageMs; return avg <= 0 ? 0 : 1000.0 / avg; }
        }
    }
}
