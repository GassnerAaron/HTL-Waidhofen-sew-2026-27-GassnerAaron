# Primzahlen parallel zählen

Die Visual-Studio-Solution `PrimzahlenThreads.sln` enthält das .NET-8-Konsolenprojekt `PrimzahlenMultiThreaded`. Standardmäßig zählen vier Threads die Primzahlen von 1.000.000 bis einschließlich 9.999.999. Jeder Arbeiter prüft sein Teilintervall per Probedivision und speichert die Anzahl. Erst wenn alle Threads beendet sind, addiert das Hauptprogramm ihre Ergebnisse.

## Bauen und starten

Im Ordner `SEW_05_PrimzahlenThreads` ausführen:

```sh
dotnet build PrimzahlenThreads.sln -c Release
dotnet run -c Release --no-build --project PrimzahlenMultiThreaded
dotnet run -c Release --no-build --project PrimzahlenMultiThreaded -- 1 1000 9999
dotnet run -c Release --no-build --project PrimzahlenMultiThreaded -- 4 --sequenziell
```

Das erste optionale Argument legt die Arbeiterzahl fest. Danach können Unter- und Obergrenze als Paar folgen. Jeder Arbeiter braucht mindestens eine Zahl. Bei einem Rest erhalten die ersten Arbeiter je eine zusätzliche Zahl. So entstehen für 1 bis 11 mit vier Arbeitern die Intervalle 1–3, 4–6, 7–9 und 10–11. Zusammen enthalten sie fünf Primzahlen.

## Laufzeiten in der Codex-Umgebung

Einzelmessung je Einstellung, Release ohne Debugger, .NET SDK 8.0.428. Die Codex-Umgebung meldete mit `Environment.ProcessorCount` zwei logische Prozessoren. Alle Läufe über das Standardintervall ergaben **586.081** Primzahlen. Der Kontrolllauf über 1000 bis 9999 ergab mit einem und vier Arbeitern jeweils **1061**.

| Arbeiter | Gesamtzeit parallel |
| ---: | ---: |
| 1 | 3.420 ms |
| 2 | 2.111 ms |
| 4 | 2.261 ms |
| 8 | 2.002 ms |
| 16 | 2.066 ms |

Zwei Arbeiter waren in diesem Lauf rund 1,6-mal so schnell wie einer. Bei mehr Arbeitern lagen die Gesamtzeiten zwischen 2,00 und 2,26 Sekunden. Die Unterschiede schwanken mit der Verteilung der CPU-Zeit.

Mit vier Arbeitern und `--sequenziell` dauerte die Zählung **3.413 ms**. In diesem Modus wartet das Hauptprogramm direkt nach jedem Start auf den jeweiligen Thread. Die vier gleich großen Teilintervalle brauchten einzeln 583, 802, 956 und 1.064 ms. Bei größeren Primzahlen muss die Probedivision mehr mögliche Teiler bis zur Quadratwurzel prüfen. Zusammengesetzte Zahlen können schon beim ersten gefundenen Teiler ausscheiden.

Im parallelen Lauf mit vier Arbeitern erschienen die verwalteten Thread-IDs in der Reihenfolge 4, 7, 6, 5. Jeder Arbeiter lief auf einem eigenen Thread. Die Reihenfolge der Ausgabe hängt davon ab, wann die Threads fertig werden. Eine Thread-ID bezeichnet den Thread im Prozess und sagt nichts über seinen Prozessorkern aus.
