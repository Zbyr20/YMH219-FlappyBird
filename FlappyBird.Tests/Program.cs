using System;

namespace FlappyBird.Tests
{
    /// <summary>
    /// Kullanım:  dotnet run --project FlappyBird.Tests              (hepsi)
    ///            dotnet run --project FlappyBird.Tests -- Clock     (adında "Clock" geçenler)
    /// Başarısız test varsa çıkış kodu 1 olur (CI için).
    /// </summary>
    public static class Program
    {
        private static readonly Type[] TestClasses = { typeof(ClockTests), typeof(GameStateTests), typeof(HighScoreStoreTests) };

        public static int Main(string[] args)
        {
            string filter = args.Length > 0 ? args[0] : null;
            return TestRunner.Run(TestClasses, filter) == 0 ? 0 : 1;
        }
    }
}
