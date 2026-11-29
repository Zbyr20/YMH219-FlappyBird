using System;
using FlappyBird.Game;

namespace FlappyBird.Tests
{
    /// <summary>FixedStepClock ve TickRateMeter: oyun hızının Timer'a bağlı olmaması.</summary>
    public static class ClockTests
    {
        /// <summary>Windows'un varsayılan zamanlayıcı çözünürlüğü (1/64 sn).</summary>
        private const double WindowsTick = 15.625;

        /// <summary>
        /// Timer'ın her tetiklenmesinde "geçen süre" olarak tickMs verip toplam adım sayısını döner.
        /// </summary>
        private static int SimulateSteps(double tickMs, double durationMs)
        {
            var clock = new FixedStepClock(20);
            int steps = 0;
            for (double t = 0; t + tickMs <= durationMs + 1e-9; t += tickMs)
                steps += clock.Advance(tickMs);
            return steps;
        }

        public static void ExactStepGivesOneStep()
        {
            var clock = new FixedStepClock(20);
            Assert.Equal(1, clock.Advance(20), "20 ms");
            Assert.Equal(0.0, clock.PendingMs, "kalan");
        }

        public static void ShortTicksAccumulate()
        {
            var clock = new FixedStepClock(20);
            Assert.Equal(0, clock.Advance(15), "ilk 15 ms");
            Assert.Equal(1, clock.Advance(15), "30 ms birikti");
            Assert.Near(10, clock.PendingMs, 1e-9, "kalan süre bir sonraki Tick'e devreder");
        }

        public static void LongTickGivesSeveralSteps()
        {
            var clock = new FixedStepClock(20);
            Assert.Equal(3, clock.Advance(65), "65 ms");
            Assert.Near(5, clock.PendingMs, 1e-9, "kalan");
        }

        /// <summary>
        /// Asıl hata: Interval = 20 olan Timer Windows'ta genellikle 2 sistem tikinde (31,25 ms)
        /// bir tetiklenir. Her Tick'te tek Update çağıran eski döngü saniyede 32 adım yapıyordu
        /// (tasarlanan 50'nin %64'ü). Yeni saat aynı Timer ile saniyede 50 adım üretir.
        /// </summary>
        public static void GameSpeedDoesNotDependOnTimerResolution()
        {
            const double oneSecond = 1000;
            int naiveSteps = (int)(oneSecond / (2 * WindowsTick));   // eski döngü: Tick başına 1 Update
            Assert.Equal(32, naiveSteps, "eski döngü, 31,25 ms Tick ile");

            Assert.Equal(50, SimulateSteps(2 * WindowsTick, oneSecond), "yeni saat, 31,25 ms Tick ile");
            Assert.Equal(50, SimulateSteps(WindowsTick, oneSecond), "yeni saat, 15,625 ms Tick ile");
            Assert.Equal(50, SimulateSteps(10, oneSecond), "yeni saat, 10 ms Tick ile");
            Assert.Equal(50, SimulateSteps(20, oneSecond), "yeni saat, tam 20 ms Tick ile");
        }

        public static void LongStallIsCappedAndDropped()
        {
            var clock = new FixedStepClock(20, maxStepsPerTick: 5);
            Assert.Equal(5, clock.Advance(3000), "3 sn donma (pencere sürükleme/debugger)");
            Assert.Equal(0.0, clock.PendingMs, "fazla süre atılmalı");
            Assert.Equal(1, clock.Advance(20), "sonra normal devam");
        }

        public static void NegativeOrNaNElapsedIsIgnored()
        {
            var clock = new FixedStepClock(20);
            Assert.Equal(0, clock.Advance(-50), "negatif");
            Assert.Equal(0, clock.Advance(double.NaN), "NaN");
            Assert.Equal(0.0, clock.PendingMs, "kalan");
        }

        public static void ResetClearsPendingTime()
        {
            var clock = new FixedStepClock(20);
            clock.Advance(19);
            clock.Reset();
            Assert.Equal(0, clock.Advance(5), "Reset sonrası 5 ms");
        }

        public static void InvalidArgumentsThrow()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new FixedStepClock(0), "stepMs = 0");
            Assert.Throws<ArgumentOutOfRangeException>(() => new FixedStepClock(20, 0), "maxSteps = 0");
        }

        public static void TickRateMeterAveragesLastSamples()
        {
            var meter = new TickRateMeter(4);
            Assert.Equal(0.0, meter.AverageMs, "boşken");
            Assert.Equal(0.0, meter.PerSecond, "boşken /sn");

            meter.Add(10); meter.Add(30);
            Assert.Near(20, meter.AverageMs, 1e-9, "iki örnek");
            Assert.Near(50, meter.PerSecond, 1e-9, "20 ms = 50 /sn");

            meter.Add(30); meter.Add(30); meter.Add(30);   // ilk örnek (10) pencereden çıkar
            Assert.Near(30, meter.AverageMs, 1e-9, "kayan pencere");
        }
    }
}
