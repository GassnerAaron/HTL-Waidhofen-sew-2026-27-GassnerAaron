using System.Diagnostics;

const int obergrenze = 5_000_000;
const int erwartet = 348_513;
const int wiederholungen = 5;

Console.WriteLine($"Logische Prozessoren: {Environment.ProcessorCount}");
Console.WriteLine("Aufwärmlauf für alle Varianten ...");
Pruefe(Zaehle(1, obergrenze));
Pruefe(MitTasks());
Pruefe(MitParallelFor());

for (int lauf = 1; lauf <= wiederholungen; lauf++)
{
    Console.WriteLine($"Lauf {lauf}");
    Messe("for", () => Zaehle(1, obergrenze));
    Messe("4 Tasks", MitTasks);
    Messe("Parallel.For", MitParallelFor);
}

static bool IstPrim(int n)
{
    if (n < 2) return false;
    for (int teiler = 2; teiler * teiler <= n; teiler++)
        if (n % teiler == 0) return false;
    return true;
}

static int Zaehle(int von, int bis)
{
    int anzahl = 0;
    for (int n = von; n <= bis; n++)
        if (IstPrim(n)) anzahl++;
    return anzahl;
}

static int MitTasks()
{
    var tasks = new Task<int>[4];
    int viertel = obergrenze / tasks.Length;
    for (int i = 0; i < tasks.Length; i++)
    {
        int von = i * viertel + 1;
        int bis = (i + 1) * viertel;
        tasks[i] = Task.Run(() => Zaehle(von, bis));
    }

    Task.WaitAll(tasks);
    int anzahl = 0;
    foreach (Task<int> task in tasks)
        anzahl += task.Result;
    return anzahl;
}

static int MitParallelFor()
{
    int anzahl = 0;
    Parallel.For(1, obergrenze + 1, n =>
    {
        if (IstPrim(n))
            Interlocked.Increment(ref anzahl);
    });
    return anzahl;
}

static void Pruefe(int anzahl)
{
    if (anzahl != erwartet)
        throw new InvalidOperationException($"Erwartet: {erwartet}, gezählt: {anzahl}");
}

static void Messe(string name, Func<int> zaehlen)
{
    var uhr = Stopwatch.StartNew();
    int anzahl = zaehlen();
    uhr.Stop();
    Pruefe(anzahl);
    Console.WriteLine($"  {name}: {anzahl} Primzahlen, {uhr.Elapsed.TotalMilliseconds:F2} ms");
}
