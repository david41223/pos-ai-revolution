# C#/WPF/Threading-Crashkurs

Ein Kurs für ca. 5 Stunden, mit dem du die 9 Hausübungen (Threading, WPF, Klassen) selbst schreiben kannst – auch wenn du noch nie mit C# oder Visual Studio gearbeitet hast.

## Was du brauchst

- Windows mit **Visual Studio** (Workload „.NET-Desktopentwicklung“)
- einen Browser

## So lernst du

1. **`crashkurs.html` im Browser öffnen** (Doppelklick, funktioniert offline).
2. **Module 1–9 der Reihe nach** durcharbeiten. Visual Studio daneben offen haben und den Code **selbst tippen**, nicht nur lesen.
3. Bei jeder Übung erst selbst probieren. Hinweise und Lösungen sind zugeklappt – erst aufklappen, wenn du nicht weiterkommst.
4. Danach die **Hausübungen nachbauen**: Plan lesen, Gerüst ausfüllen, mit der Musterlösung vergleichen.
5. Zum Schluss das **Cheat-Sheet** auswendig aufschreiben.

Häkchen im Kurs speichern deinen Fortschritt im Browser. Ein Zeitplan mit Pausen steht im letzten Abschnitt des Kurses.

## Die fertigen Lösungen starten

1. `loesungen/Loesungen.sln` in Visual Studio öffnen.
2. Im Projektmappen-Explorer: Rechtsklick auf ein Projekt → **„Als Startprojekt festlegen“**.
3. **F5** drücken.

Floodfill hat eine eigene Mappe: `loesungen/05_Floodfill/Floodfill.sln`.

Die beiden Konsolenprogramme (01 und 02) haben feste Werte oben in `Main` – zum Ausprobieren dort ändern.

## Wenn etwas nicht geht

| Problem | Lösung |
|---|---|
| Fehler `NETSDK1045` beim Erstellen | Doppelklick aufs Projekt, in der `.csproj` `net10.0` auf deine .NET-Version ändern (z. B. `net8.0`) |
| Floodfill fragt nach einer neueren .NET-Framework-Version | mit OK bestätigen |
| Programm lässt sich nicht neu starten („Datei ist gesperrt“) | altes Programm läuft noch: Umschalt+F5 |

## Was in diesem Ordner liegt

| Ordner / Datei | Inhalt |
|---|---|
| `crashkurs.html` | der Kurs |
| `loesungen/` | Musterlösungen aller 9 Hausübungen als Visual-Studio-Projekte |
| `achterbahn/`, `kreuzung/`, … | die Original-Angaben |
| `_kurs-quelle/` | Quelle, aus der `crashkurs.html` gebaut wird (zum Lernen nicht nötig) |

## Gut zu wissen

Alle Lösungen kompilieren fehlerfrei, und die Thread-Logik wurde automatisch getestet. Die Fenster selbst wurden aber nie gestartet (der Kurs entstand unter Linux) – wenn eine Oberfläche komisch aussieht oder etwas nicht reagiert, liegt es daran.
