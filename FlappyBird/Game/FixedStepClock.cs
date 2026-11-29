using System;

namespace FlappyBird.Game
{
    /// <summary>
    /// Sabit zaman adımlı (fixed timestep) oyun saati.
    ///
    /// Sorun: Oyun fiziği (yer çekimi, boru hızı) "her Update'te şu kadar piksel" olarak
    /// yazılmıştır ve 20 ms'lik adımlara göre ayarlanmıştır. Ama System.Windows.Forms.Timer
    /// tam 20 ms'de bir tetiklenmez; Windows'un sistem saati varsayılan olarak ~15,6 ms
    /// çözünürlüklüdür, bu yüzden Interval = 20 genellikle ~31 ms'ye yuvarlanır. Sonuç:
    /// oyun beklenenden ~%35 yavaş akar ve hızı bilgisayara göre değişir.
    ///
    /// Çözüm: Timer'a "ne zaman çağrıldığını" sorma, gerçekten geçen süreyi (Stopwatch)
    /// biriktir ve biriken süre kadar sabit adım çalıştır. 31 ms geçtiyse 1 adım yapılır,
    /// kalan 11 ms bir sonraki Tick'e devreder. Böylece fizik her bilgisayarda aynı hızda akar.
    /// Unity'deki FixedUpdate / Time.fixedDeltaTime aynı fikirdir.
    /// </summary>
    public class FixedStepClock
    {
        private double _accumulatorMs;

        /// <summary>Bir fizik adımının süresi (ms).</summary>
        public double StepMs { get; private set; }

        /// <summary>
        /// Tek Tick'te en fazla kaç adım yapılır. Pencere sürüklenirken ya da debugger'da
        /// beklerken biriken saniyeler bir anda oynatılırsa kuş "ışınlanır"; bu sınırın
        /// üstündeki süre atılır ("spiral of death" koruması).
        /// </summary>
        public int MaxStepsPerTick { get; private set; }

        /// <summary>Henüz adıma dönüşmemiş biriken süre (ms). Her zaman 0 ≤ değer &lt; StepMs.</summary>
        public double PendingMs { get { return _accumulatorMs; } }

        public FixedStepClock(double stepMs, int maxStepsPerTick = 5)
        {
            if (stepMs <= 0) throw new ArgumentOutOfRangeException("stepMs");
            if (maxStepsPerTick < 1) throw new ArgumentOutOfRangeException("maxStepsPerTick");
            StepMs = stepMs;
            MaxStepsPerTick = maxStepsPerTick;
        }

        /// <summary>
        /// Son çağrıdan bu yana geçen gerçek süreyi ekler ve şimdi çalıştırılması gereken
        /// adım sayısını döner (0 olabilir).
        /// </summary>
        public int Advance(double elapsedMs)
        {
            if (double.IsNaN(elapsedMs) || elapsedMs < 0) elapsedMs = 0;

            _accumulatorMs += elapsedMs;
            int steps = (int)(_accumulatorMs / StepMs);

            if (steps > MaxStepsPerTick)
            {
                _accumulatorMs = 0;   // fazla süreyi at, geride kalmaya çalışma
                return MaxStepsPerTick;
            }

            _accumulatorMs -= steps * StepMs;
            return steps;
        }

        /// <summary>Biriken süreyi sıfırlar (ör. yeni oyun başlarken).</summary>
        public void Reset()
        {
            _accumulatorMs = 0;
        }
    }
}
