# SEW 06 – Multithreading: Synchronisation

Die Original-Projektmappe `Multithreading_Fehlersuche.sln` enthält drei .NET-8-Konsolenprojekte. Im Übungsordner baut `dotnet build Multithreading_Fehlersuche.sln -c Release` alle drei. Mit `dotnet run -c Release --no-build --project Snippet1_Kinokasse` startet die Kinokasse. Für die anderen Programme den jeweiligen Projektordner angeben.

## Kinokasse

Die Endausgabe lautet `Verkauft: 10, frei: 0`. Im Startercode liegt die Race Condition zwischen `if (kasse.FreiePlaetze >= 2)` und `kasse.Verkaufe(2)`. Bei zwei freien Plätzen können zwei Kunden die Prüfung bestehen, bevor einer abbucht. Nach beiden Abbuchungen wären −2 Plätze frei. Jetzt prüft und bucht `Verkaufe` unter derselben Sperre. Der Rückgabewert zeigt an, ob der Kunde den Kauf melden soll.

## Supermarkt

Jede Kassa meldet 100.000 €, gemeinsam ergeben sie 300.000 €. Jede Kassa hat ihr eigenes Sperrobjekt und ihre eigene Variable `umsatz`. Verschiedene Kassen können ihre Sperren gleichzeitig halten und dadurch dieselbe statische Variable `tagesumsatz` gleichzeitig lesen und überschreiben. Dabei gehen Buchungen verloren. `Interlocked.Add` führt die gemeinsame Addition atomar aus. Eine zweite Möglichkeit ist eine gemeinsame statische Sperre um die Änderung des Tagesumsatzes. Das Programm liest die Summen nach allen `Join()`-Aufrufen.

## Logistik

Im Startercode hält Thread 1 die Sperre Wien und wartet auf Linz. Gleichzeitig hält Thread 2 die Sperre Linz und wartet auf Wien. Dieser Wartezyklus ist ein Deadlock. `lock` wartet auf die Freigabe, deshalb entsteht keine Exception. Beide Umbuchungsrichtungen holen jetzt die Sperren in aufsteigender Reihenfolge der festen Lager-IDs. Die Bestandsprüfung, Abbuchung und Gutschrift laufen unter beiden Sperren.

Die Ausgabe zeigt die beiden Endbestände. Zusammen ergeben sie 2.000, und beide sind mindestens 0. Wenn alle Umbuchungen gelingen, bleiben in jedem Lager 1.000. Bei zu wenig Bestand können einzelne Versuche entfallen, daher hängen die Endbestände von der Thread-Reihenfolge ab.

## Prüfung

Release-Build mit .NET SDK 8.0.428 in der Codex-Umgebung, 0 Warnungen und 0 Fehler. Je 20 Läufe prüften fünf erfolgreiche Kinokäufe und die Endausgabe, alle vier Supermarkt-Umsätze sowie Gesamtmenge und nichtnegative Bestände der Logistik. Jeder Lauf hatte ein Timeout von fünf Sekunden.
