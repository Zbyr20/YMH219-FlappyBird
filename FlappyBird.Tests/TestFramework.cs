using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace FlappyBird.Tests
{
    /// <summary>Bir test başarısız olduğunda fırlatılır.</summary>
    public class AssertException : Exception
    {
        public AssertException(string message) : base(message) { }
    }

    /// <summary>xUnit'in Assert sınıfının çok küçük bir benzeri.</summary>
    public static class Assert
    {
        public static void True(bool condition, string message)
        {
            if (!condition) throw new AssertException(message);
        }

        public static void Equal<T>(T expected, T actual, string what)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new AssertException(what + ": beklenen <" + expected + ">, gelen <" + actual + ">");
        }

        public static void Near(double expected, double actual, double tolerance, string what)
        {
            if (Math.Abs(expected - actual) > tolerance)
                throw new AssertException(what + ": beklenen ~" + expected + " (±" + tolerance + "), gelen " + actual);
        }

        public static void Throws<TEx>(Action action, string what) where TEx : Exception
        {
            try { action(); }
            catch (TEx) { return; }
            catch (Exception ex) { throw new AssertException(what + ": " + typeof(TEx).Name + " bekleniyordu, " + ex.GetType().Name + " geldi"); }
            throw new AssertException(what + ": " + typeof(TEx).Name + " bekleniyordu, hata fırlatılmadı");
        }
    }

    /// <summary>
    /// Verilen sınıflardaki her parametresiz public static void metodu bir test olarak çalıştırır.
    /// Başarısız test sayısını döner.
    /// </summary>
    public static class TestRunner
    {
        public static int Run(IEnumerable<Type> testClasses, string filter)
        {
            int passed = 0, failed = 0;
            var total = Stopwatch.StartNew();

            foreach (Type type in testClasses)
            {
                foreach (MethodInfo m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                                             .Where(x => x.GetParameters().Length == 0 && x.ReturnType == typeof(void)))
                {
                    string name = type.Name + "." + m.Name;
                    if (filter != null && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;

                    try
                    {
                        m.Invoke(null, null);
                        passed++;
                        Console.WriteLine("  OK    " + name);
                    }
                    catch (TargetInvocationException tie)
                    {
                        failed++;
                        Exception ex = tie.InnerException;
                        Console.WriteLine("  FAIL  " + name);
                        Console.WriteLine("        " + (ex is AssertException ? ex.Message : ex.ToString()));
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine(passed + " passed, " + failed + " failed (" + total.ElapsedMilliseconds + " ms)");
            return failed;
        }
    }
}
