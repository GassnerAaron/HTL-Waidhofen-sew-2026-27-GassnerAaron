using System;
using System.Diagnostics;

namespace PrimzahlenMultiThreaded;

internal sealed class PrimeWorker(int id, long von, long bis)
{
    public int Id { get; } = id;
    public long Von { get; } = von;
    public long Bis { get; } = bis;
    public long Ergebnis { get; private set; }

    public static bool IstPrim(long n)
    {
        if (n < 2 || n % 2 == 0)
            return n == 2;

        // Division vermeidet einen Überlauf bei teiler * teiler.
        for (long teiler = 3; teiler <= n / teiler; teiler += 2)
            if (n % teiler == 0)
                return false;

        return true;
    }

    public void Berechne()
    {
        var uhr = Stopwatch.StartNew();
        long anzahl = 0;
        for (long n = Von; ; n++)
        {
            if (IstPrim(n))
                anzahl++;
            if (n == Bis)
                break;
        }
        uhr.Stop();
        Ergebnis = anzahl;
        Console.WriteLine($"Arbeiter {Id} (Thread {Environment.CurrentManagedThreadId}): [{Von}, {Bis}] | {Ergebnis} Primzahlen | {uhr.Elapsed.TotalMilliseconds:F2} ms");
    }
}
