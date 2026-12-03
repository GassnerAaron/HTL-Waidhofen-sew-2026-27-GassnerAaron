# ThreadPool und Task Parallel Library

Im Projektordner starten:

```sh
dotnet run -c Release
```

Alle Varianten zählen die Primzahlen von 1 bis einschließlich 5.000.000 mit derselben Probedivision. Die vier Tasks bearbeiten je 1.250.000 Zahlen und liefern getrennte Teilsummen. Bei `Parallel.For` erhöht `Interlocked.Increment` den gemeinsamen Zähler atomar.

## Laufzeiten

Gemessen mit `Stopwatch` in der Codex-Umgebung mit zwei logischen Prozessoren und .NET SDK 8.0.428. Auf einen ungemessenen Aufwärmlauf pro Variante folgten fünf Messläufe im Release-Modus. Jedes Ergebnis war **348.513**.

| Lauf | Sequenzielle for-Schleife (ms) | Vier Tasks (ms) | Parallel.For (ms) |
| ---: | ---: | ---: | ---: |
| 1 | 1183,98 | 725,81 | 569,53 |
| 2 | 1162,82 | 736,90 | 550,51 |
| 3 | 1173,36 | 696,69 | 613,93 |
| 4 | 1139,37 | 783,61 | 665,83 |
| 5 | 1153,43 | 873,84 | 649,15 |
| Median | 1162,82 | 736,90 | 613,93 |

Gemessen am Median waren die vier Tasks rund 1,58-mal und `Parallel.For` rund 1,89-mal so schnell wie die sequenzielle Schleife. Bei vier festen Vierteln kann die Arbeit ungleich verteilt sein, weil die Probedivision bei größeren Primzahlen mehr Teiler prüft. `Parallel.For` kann die Iterationen in kleineren Abschnitten an die verfügbaren Threads verteilen. Die Zeiten enthalten auch das Starten und Warten der Tasks beziehungsweise das Zusammenführen der Zählung.
