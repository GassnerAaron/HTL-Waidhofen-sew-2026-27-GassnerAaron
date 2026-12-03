using System;
using System.Diagnostics;
using System.Threading;

namespace PrimzahlenMultiThreaded;

internal static class Program
{
    static int Main(string[] args)
    {
        int anzahl = 4;
        long von = 1_000_000, bis = 9_999_999;
        bool sequenziell = args.Length > 0 && args[^1] == "--sequenziell";
        int parameter = args.Length - (sequenziell ? 1 : 0);

        if (parameter is not (0 or 1 or 3)
            || (parameter >= 1 && !int.TryParse(args[0], out anzahl))
            || (parameter == 3 && (!long.TryParse(args[1], out von) || !long.TryParse(args[2], out bis))))
        {
            Console.Error.WriteLine("Aufruf: PrimzahlenMultiThreaded [Arbeiter [Von Bis]] [--sequenziell]");
            return 1;
        }

        // Auch die Differenz zweier gültiger long-Grenzen kann long übersteigen.
        Int128 laenge = (Int128)bis - von + 1;
        if (anzahl < 1 || anzahl > laenge)
        {
            Console.Error.WriteLine("Das Intervall muss pro Arbeiter mindestens eine Zahl enthalten und die Arbeiterzahl muss positiv sein.");
            return 1;
        }

        Console.WriteLine($"Logische Prozessoren: {Environment.ProcessorCount} | Modus: {(sequenziell ? "sequenziell" : "parallel")}");
        var uhr = Stopwatch.StartNew();
        var arbeiter = new PrimeWorker[anzahl];
        var threads = new Thread[anzahl];
        Int128 start = von;
        Int128 basis = laenge / anzahl;
        Int128 rest = laenge % anzahl;
        for (int i = 0; i < anzahl; i++)
        {
            Int128 ende = start + basis - 1 + (i < rest ? 1 : 0);
            arbeiter[i] = new PrimeWorker(i + 1, (long)start, (long)ende);
            threads[i] = new Thread(arbeiter[i].Berechne);
            start = ende + 1;
        }

        foreach (var thread in threads)
        {
            thread.Start();
            if (sequenziell)
                thread.Join();
        }
        if (!sequenziell)
            foreach (var thread in threads)
                thread.Join();

        long gesamt = 0;
        foreach (var worker in arbeiter)
            gesamt += worker.Ergebnis;
        uhr.Stop();
        Console.WriteLine($"Primzahlen insgesamt: {gesamt}");
        Console.WriteLine($"Gesamtdauer: {uhr.Elapsed.TotalMilliseconds:F2} ms");
        return 0;
    }
}
