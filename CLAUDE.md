# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

# C#/WPF/Threading-Crashkurs für die Praktische Arbeit

## Deine Aufgabe

In diesem Ordner liegen **9 Hausübungen** (Angaben und eventuell meine Lösungen bzw. Code-Vorlagen) aus der 4. Klasse HTL. Daraus erstellst du **eine einzige, eigenständige HTML-Datei**: einen interaktiven Crashkurs, mit dem ich C#, Visual Studio und WPF in **ca. 4–5 Stunden** so weit lerne, dass ich **jede dieser Hausübungen ohne Hilfe selbst schreiben kann**.

Die Praktische Arbeit prüft genau die Inhalte dieser Hausübungen, hauptsächlich **Threading, WPF-GUI und Klassen/OOP**. Der Kurs dient nur diesem einen Ziel.

## Mein Ausgangsniveau

- Ich habe praktisch **noch nie mit C#, Visual Studio oder WPF gearbeitet**.
- Programmieren an sich (Variablen, Schleifen, Funktionen, Grundidee von Klassen) kenne ich aus anderen Sprachen der HTL. Erkläre also **C#-spezifisch und schnell**, nicht „was ist eine Schleife“.
- Ich habe nur wenige Stunden. Jede Minute im Kurs muss sich in der Prüfung auszahlen.

> Optional: Wenn ich hier etwas ergänzt habe, berücksichtige es:
>
> - Erlaubt bei der PA (Internet / eigene Unterlagen / Doku / nichts): Internetaccess (natürlich ohne AI und nachrichten senden empfangen etc) , eigener USB Stick
> - .NET-/Visual-Studio-Version in der Schule: Insider denke ich 

------

## Oberste Regel: Nur das, was in den Hausübungen vorkommt

- **Alle Inhalte müssen sich auf die Hausübungen zurückführen lassen. Async und await kannst du aber trotzdem auch machen** Kein LINQ, , kein MVVM, keine Datenbanken, keine Generics, keine Events usw., **außer sie kommen in den Hausübungen vor** (oder werden von deren Angabe oder Vorlage eindeutig vorausgesetzt).
- Nutze **dieselben Klassen, APIs und Muster wie die Hausübungen** (z. B. `Thread` vs. `Task`, `Dispatcher.Invoke` vs. `BeginInvoke`, `lock` vs. `Monitor`, `Grid` vs. `StackPanel`, Code-Behind vs. Binding). Wenn die Übungen einen bestimmten Weg gehen, lehrst du **diesen Weg** und nicht eine „modernere“ Alternative. Alternativen höchstens als einzeiliger Hinweis.
- Grundlagen, die nirgends direkt vorkommen, aber zwingend nötig sind, um die Übungen zu verstehen (z. B. Grundsyntax, Properties, `List<T>`), kommen nur **so knapp wie möglich** hinein.
- Wenn du unsicher bist, ob etwas relevant ist: **weglassen.**

------

## Was tatsächlich im Ordner liegt (Stand 2026-11-16)

Kein Git-Repo. **`crashkurs.html` ist erzeugt** (Stand 2026-11-16) – nie direkt bearbeiten, sondern die Quelle in `_kurs-quelle/teile/*.html` ändern und neu bauen:

```bash
_kurs-quelle/check.sh                          # baut crashkurs.html UND kompiliert alle Codeblöcke mit check=...
export PATH="$HOME/.dotnet:$PATH"              # .NET SDK 10 liegt in ~/.dotnet, ist aber nicht im PATH
dotnet build loesungen/Loesungen.sln           # 8 Lösungen (WPF kompiliert unter Linux dank loesungen/Directory.Build.props)
(cd loesungen/_logiktest && dotnet run)        # Thread-Logik von HÜ 3, 4, 8, 9 ohne Fenster testen (~20 s)
```

- `loesungen/01_…` bis `09_…`: Musterlösungen. Der Kurs bindet sie per `@@include` ein – Lösung ändern, dann neu bauen. `05_Floodfill` ist die kopierte Lehrer-Vorlage (altes Format, unter Linux nicht baubar; nur `MainWindow.xaml.cs` geändert, der Auszug im Kurs ist von Hand kopiert).
- **Vorgabe von mir:** Ich kläre nichts mit dem Lehrer. Unklarheiten in den Angaben selbst entscheiden und die Entscheidung im Kurs kurz begründen – keine „frag den Lehrer“-Hinweise.
- **Vorgabe von mir:** Programme müssen direkt mit F5 in Visual Studio starten – **feste Werte im Code statt Befehlszeilenargumenten** (betrifft HÜ 1 und 2; `args` wird im Kurs nur kurz erklärt).
- Im Kurs gilt `Dispatcher.BeginInvoke` als Standard (kein Absturz beim Schließen, kein Deadlock), `Invoke` nur wo ein Wert zurückkommt. `Join` und `IsBackground` werden gebraucht (HÜ 1, 2, 8, 9).
- Das XAML der Angabe HÜ 7 (`<RotateTransform Name="rotate">`) kompiliert nicht (MC3072) – es muss `x:Name` sein.

- **9 Ordner, je eine `angabe.md`.** Nur `floodfill/` enthält Code (Vorlage des Lehrers). **Es gibt keine eigenen Lösungen von mir** – jede Musterlösung entsteht neu, es gibt nichts zu korrigieren.
- **Bilder der Angaben fehlen:** Die Grafiken (Philosophen, Floodfill, Achterbahn-„Orientierungshilfe“) sind eduvidual-Links hinter Login bzw. gar nicht vorhanden. GUI-Layouts sind deshalb selbst festgelegt.
- **Zwei Projekttypen:** `multithreaded_counter` und `primzahlberechnung` sind **Konsolenprojekte mit Befehlszeilenargumenten** (`args`); die anderen sieben sind WPF. Der VS-Teil muss beides abdecken, inkl. wo man in VS die Argumente setzt.
- **Zwei .NET-Welten:**
  - Neue Projekte: modernes .NET. Die Angaben setzen es voraus (`OpenFolderDialog` gibt es erst ab .NET 8; „`Thread.Abort()` wird in .NET Core nicht mehr unterstützt“; `WebClient` ist „veraltet“ → Warnung `SYSLIB0014`, kein Fehler).
  - `floodfill/Floodfill/` ist ein altes VS-2010-Projekt: **.NET Framework 4.0 Client Profile, x86, Namespace `PixelDraw`** (nicht `Floodfill`). Aktuelles Visual Studio bietet beim Öffnen vermutlich ein Retargeting auf 4.8 an (nicht verifiziert) – als Stolperfalle im Kurs erwähnen.
- **Floodfill-Vorlage** (`MainWindow.xaml.cs`): Aus einem Worker-Thread nur `getPixelThreaded` / `setPixelThreaded` verwenden (kapseln `_wb.Dispatcher.Invoke`); `getPixel` / `setPixel` nur im UI-Thread. Zu ergänzen ist allein `drawing_MouseLeftButtonDown`. Fallen: `Color` vor dem Thread-Start in eine lokale Variable kopieren; die Helfer liefern außerhalb des Bildes **und bei x = 0 / y = 0** `Colors.Transparent` bzw. tun nichts; rekursiver Floodfill über 390×500 Pixel sprengt den Standard-Stack eines Threads (`new Thread(start, maxStackSize)` oder iterativ).

### In den Angaben wörtlich genannte APIs (entscheidet die „Oberste Regel“)

- **Threading:** `Thread`, `Thread.Sleep`, `bool`-Stopp-Flag + `Thread.Interrupt()`, `ThreadPool.QueueUserWorkItem(new WaitCallback(Worker), data)` mit `data as Dataobjekt`, `Monitor.Wait` / `Pulse` (setzt `lock` voraus), `Dispatcher.Invoke(new Action(() => …))` und `Dispatcher.BeginInvoke`.
  **Nicht genannt:** `Task`, `Semaphore`, `Mutex`, `Interlocked` → höchstens Einzeiler. (`Join` und `IsBackground` sind auch nicht genannt, aber nötig – siehe oben.) „Signale“ (Kreuzung/Ampel) ist nicht definiert → mit `Wait` / `PulseAll` gelöst.
- **WPF:** `Label`, `TextBox` (inkl. `Background = Brushes.…`), `Button`, `ListBox` (`Items.Add` + `ScrollIntoView`), `ComboBox`, `ProgressBar`, `Image`, `Storyboard` + `RotateTransform` + `FindResource`, `OpenFolderDialog`; Layout der Vorlage: `DockPanel` + `StackPanel` + `Grid`; durchgehend Code-Behind, kein Binding.
- **Sonstiges:** `Random`, `enum`, `virtual` / `override` + Vererbung, `ToString()`, `out`-Parameter, `List<int>`, `Stopwatch`, `Directory`, `FileStream`, `JpegBitmapEncoder` / `BitmapFrame`, `WebClient.DownloadFile`.

### Was auf diesem Rechner prüfbar ist

Linux mit .NET SDK 10 in `~/.dotnet` (nicht im PATH), `node`, `firefox`. Konsolenprogramme lassen sich bauen **und ausführen**, WPF nur **kompilieren** (kein Fenster) – im Abschlussbericht ehrlich sagen, dass kein Fenster gestartet wurde. Das alte `Floodfill.csproj` lässt sich hier gar nicht bauen; seine Quelltexte nur in einem temporären SDK-Projekt (`net10.0-windows`, `UseWPF`, `EnableWindowsTargeting`) prüfen.

------

## Arbeitsablauf (in dieser Reihenfolge)

### Schritt 1: Alles einlesen

1. Liste **alle Dateien** im Ordner rekursiv auf (PDF, DOCX, TXT, MD, `.cs`, `.xaml`, `.csproj`, `.sln`, Bilder, ZIPs). ZIPs entpacken, `bin/`, `obj/` und `.vs/` ignorieren. (Wobei die meisten Angaben eigentlich nur .md files sind und man selber alles erstellen muss)
2. Lies **jede Angabe vollständig**, inklusive Bildern/Screenshots der geforderten GUI. Lies jeden vorhandenen Code vollständig.
3. Halte pro Hausübung fest:
   - Thema und geforderte Funktionalität
   - verwendete C#-Sprachmittel (Klassen, Properties, Konstruktoren, Vererbung, Interfaces, Collections, Exceptions …)
   - verwendete WPF-Elemente (Controls, Layout-Panels, Events, Eigenschaften im XAML, Dialoge, Timer …)
   - verwendete Threading-Mittel (`Thread`, `ThreadStart`, `Join`, `Sleep`, `IsBackground`, `lock`, `Monitor`, `Dispatcher`, Semaphoren, `Task` …)
   - typische Stolperfallen dieser konkreten Übung
   - Visual-Studio-Handgriffe, die man dafür braucht (Projekt anlegen, Klasse hinzufügen, Event-Handler erzeugen, Debuggen …)

### Schritt 2: Konzept-Matrix bauen

Erstelle eine Matrix **Konzept × Hausübung** und zähle, wie oft jedes Konzept vorkommt. Daraus ergibt sich die Priorität:

- Kommt in vielen Übungen vor → ausführlich, mit mehreren Übungen
- Kommt in einer Übung vor → kompakt, aber vollständig genug, um die Übung zu lösen
- Kommt in keiner vor → nicht in den Kurs

Diese Matrix kommt als **Übersichtstabelle an den Anfang** des Kurses, damit ich sehe, wofür ich was lerne.

### Schritt 3: Kursstruktur planen

- Ordne die Module **nach Abhängigkeit** (was man zuerst können muss) und nicht nach Hausübungs-Nummer.
- Gib jedem Modul eine **Zeitschätzung**. Die Summe muss bei **ca. 4–5 Stunden** liegen, inklusive Üben. Wenn es mehr wird, kürze bei den seltenen Konzepten.
- Vorgeschlagene Grobstruktur (an die tatsächlichen Übungen anpassen):
  1. **Start (≈15 min):** Visual Studio: WPF-Projekt anlegen (richtiges Template, .NET-Version wie in den Übungen), Aufbau eines Projekts (`MainWindow.xaml` / `.xaml.cs`, `App.xaml`), Klasse hinzufügen, Starten, Haltepunkte und Debugging, häufige Fehlermeldungen.
  2. **C# im Schnelldurchlauf:** nur die Syntax, die in den Übungen vorkommt.
  3. **Klassen & OOP**, so wie in den Übungen verwendet.
  4. **WPF-GUI:** XAML-Layout, die verwendeten Controls, Event-Handler, Daten aus Textboxen lesen/parsen, Ausgabe in Labels/Listen.
  5. **Threading:** Threads starten/stoppen, Parameter übergeben, Synchronisation, **GUI-Updates aus anderen Threads (Dispatcher)**, Race Conditions und Deadlocks anhand der Übungen.
  6. **Alles zusammen:** WPF und Threads und eigene Klassen, wie in den komplexesten Hausübungen.
  7. **Hausübungen nachbauen:** eine Sektion pro Hausübung (siehe unten).
  8. **Cheat-Sheet & Prüfungsstrategie.**

### Schritt 4: HTML erstellen

Siehe die Abschnitte „Inhalt pro Modul“ und „Technische Anforderungen an die HTML“.

### Schritt 5: Prüfen (Pflicht, bevor du fertig meldest)

Siehe Abschnitt „Abschlussprüfung“.

------

## Inhalt pro Modul

Jedes Modul enthält:

1. **Wozu?** Ein Satz, in welchen Hausübungen das vorkommt (mit Nummern).
2. **Kurze Erklärung:** knapp und auf Deutsch, Fachbegriffe auf Englisch belassen (so wie im Code). Keine Romane.
3. **Code-Snippets:** kurz, vollständig, kommentiert, **im Stil und mit den Namenskonventionen der Hausübungen**. Bei WPF immer **XAML und Code-Behind zusammen** zeigen. Snippets müssen so in Visual Studio funktionieren (inkl. nötiger `using`s).
4. **Häufige Fehler:** konkrete Fehler mit der echten Fehlermeldung, z. B. `InvalidOperationException` beim Zugriff auf ein Control aus einem fremden Thread, fehlendes `lock`, `int.Parse` bei leerer TextBox, Fenster schließt sich, Thread läuft weiter.
5. **Übungen** in steigender Schwierigkeit:
   - **Mini-Checks** (Was gibt der Code aus? Wo ist der Bug? Lückentext), Antwort per Klick aufdeckbar
   - **Code-Übungen**, die sich an Teilen der Hausübungen orientieren, mit **gestaffelten Hinweisen** (Hinweis 1 → Hinweis 2 → Lösung, jeweils einzeln aufklappbar)
   - Die Lösung ist immer versteckt, bis ich sie aufklappe.
6. **Merke-Box:** 2–4 Punkte, die ich mir für die Prüfung merken muss.

## Sektion „Hausübungen nachbauen“ (wichtigster Teil)

Pro Hausübung eine eigene Sektion:

- **Kurzfassung der Angabe** in eigenen Worten
- **Welche Module ich dafür brauche** (Links)
- **Lösungsplan in Schritten:** Welche Klassen? Welches XAML-Layout? Welche Threads? Wer synchronisiert was? In welcher Reihenfolge baue ich das in Visual Studio?
- **Gerüst/Skeleton** zum Selbst-Ausfüllen (mit `// TODO`)
- **Musterlösung**, versteckt und aufklappbar. Wenn meine eigene Lösung im Ordner liegt: diese als Basis nehmen, aber **Fehler korrigieren und die Korrekturen erklären**.
- **Selbsttest:** „Kann ich das in X Minuten ohne Nachschauen?“ mit Checkbox

## Cheat-Sheet & Prüfungsstrategie (am Ende)

- **Ein Cheat-Sheet** mit allen Mustern aus den Übungen zum Auswendiglernen: Thread starten, Dispatcher-Update, lock-Muster, Standard-XAML-Layout, Event-Handler, Klasse mit Properties/Konstruktor usw.
- **Ablauf für die PA:** in welcher Reihenfolge man eine Aufgabe angeht, was man zuerst lauffähig macht, wie man bei einem Fehler debuggt, Zeiteinteilung.
- **Top-10-Fehler**, die in der PA Punkte kosten.
- Ein **Lernplan** für die 4–5 Stunden (welches Modul wann, wo Pausen sinnvoll sind).

------

## Technische Anforderungen an die HTML

- **Eine einzige Datei** `crashkurs.html`, komplett eigenständig: CSS und JS inline, **keine CDNs, keine externen Fonts/Bibliotheken**. Sie muss offline funktionieren.
- **Syntax-Highlighting für C# und XAML** selbst umsetzen (kleiner eigener Highlighter in JS oder vorab eingefärbtes HTML). Gut lesbar und robust.
- **Kopier-Button** an jedem Code-Block.
- **Navigation:** feste Seitenleiste mit allen Modulen und Hausübungs-Sektionen, aktuelle Position hervorgehoben, Zeitschätzung pro Modul sichtbar.
- **Fortschritt:** Checkbox „erledigt“ pro Modul/Übung, Fortschrittsbalken gesamt; Speicherung in `localStorage` (in `try/catch` gekapselt, damit nichts kaputtgeht, wenn es nicht verfügbar ist).
- **Aufklappbare Lösungen und Hinweise** (`<details>`/`<summary>` oder gleichwertig).
- **Hell/Dunkel-Modus** umschaltbar, angenehm für mehrere Stunden Lesen.
- **Suchfeld**, das Module/Abschnitte filtert.
- Sauberes, ruhiges, modernes Design; gut lesbar auf Laptop-Bildschirmen. Kein Schnickschnack, der vom Lernen ablenkt.
- Sprache: **Deutsch** (Code und Fachbegriffe Englisch).

------

## Abschlussprüfung (bevor du fertig meldest)

1. **Abdeckung:** Gehe jede Hausübung erneut durch und prüfe, ob **jedes** darin benötigte Konzept, jede API und jedes Control im Kurs erklärt und geübt wird. Ergänze Lücken.
2. **Nichts Überflüssiges:** Entferne Inhalte, die in keiner Hausübung gebraucht werden.
3. **Code-Korrektheit:** Prüfe jedes Snippet und jede Musterlösung sorgfältig auf Compiler- und Logikfehler (Klammern, `using`s, Event-Signaturen, `x:Name` in XAML passend zum Code-Behind, Thread-Sicherheit). Wenn ein .NET SDK verfügbar ist, kompiliere die Nicht-GUI-Teile (z. B. als Konsolenprojekt) bzw. auf Windows auch das WPF-Projekt. Sag mir ehrlich, was du nicht ausführen konntest.
4. **Zeitbudget:** Summe der Zeitschätzungen = ca. 4–5 h?
5. **HTML funktioniert:** keine JS-Fehler, alle Links der Navigation funktionieren, Aufklappen, Kopieren, Fortschritt und Dark-Mode gehen.
6. Melde mir am Ende kurz:
   - welche Dateien du gelesen hast (und welche nicht lesbar waren)
   - die Konzept-Matrix in Kurzform
   - was du ggf. bewusst weggelassen hast und warum
   - Unklarheiten in den Angaben und wie du sie entschieden hast

## Was du NICHT tun sollst

- Keine Themen „der Vollständigkeit halber“ hinzufügen.
- Keine mehrseitigen Theorie-Abschnitte; Lernen passiert über Code und Üben.
- Keine Lösungen offen sichtbar, bevor ich es selbst versucht habe.
- Die Original-Dateien im Ordner nicht verändern. Erstelle nur `crashkurs.html` (und bei Bedarf einen Unterordner für Testprojekte).