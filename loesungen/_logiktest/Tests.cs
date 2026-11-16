// Prüft die Thread-Logik der Lösungen 3, 4, 8 und 9 (ohne Fenster).  Start: dotnet run
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Threading;

static class Tests
{
    static int failed = 0;
    static object consoleLock = new object();

    static void Check(bool ok, string what)
    {
        lock (consoleLock)
        {
            Console.WriteLine((ok ? "  ok    " : "  FEHLER ") + what);
            if (!ok) failed++;
        }
    }

    static int Main()
    {
        Thread[] tests =
        {
            new Thread(Philosophen), new Thread(DreiRaucher), new Thread(Achterbahn),
            new Thread(() => Kreuzung("Crossroad")), new Thread(() => Kreuzung("LargeCrossroad")),
            new Thread(() => Kreuzung("AmpelCrossroad")), new Thread(() => Kreuzung("SensorAmpelCrossroad")),
        };
        foreach (Thread t in tests) t.Start();
        foreach (Thread t in tests) t.Join();
        Console.WriteLine(failed == 0 ? "ALLE TESTS OK" : failed + " TEST(S) FEHLGESCHLAGEN");
        return failed;
    }

    // ---------- 3: Philosophen ----------
    static void Philosophen()
    {
        for (int run = 1; run <= 2; run++)
        {
            // Lauf 1: normaler Betrieb.  Lauf 2: Deadlock provozieren (alle nehmen gleichzeitig die linke Gabel)
            global::Philosophen.Philosopher.ThinkTime = run == 1 ? 20 : 0;
            global::Philosophen.Philosopher.ThinkVariance = run == 1 ? 10 : 0;
            global::Philosophen.Philosopher.EatTime = 20;
            global::Philosophen.Philosopher.EatVariance = 10;
            global::Philosophen.Philosopher.ForkTime = run == 1 ? 3 : 150;

            TextBox[] status = new TextBox[5];
            int[] meals = new int[5];
            int neighboursEating = 0;
            for (int i = 0; i < 5; i++)
            {
                int me = i;
                status[i] = new TextBox();
                status[i].Changed = () =>
                {
                    if (!status[me].Text.EndsWith("isst")) return;
                    meals[me]++;
                    if (status[(me + 1) % 5] != null && status[(me + 1) % 5].Text.EndsWith("isst")) neighboursEating++;
                    if (status[(me + 4) % 5] != null && status[(me + 4) % 5].Text.EndsWith("isst")) neighboursEating++;
                };
            }
            var forks = Enumerable.Range(0, 5).Select(i => new global::Philosophen.Fork()).ToArray();
            var phils = Enumerable.Range(0, 5).Select(i => new global::Philosophen.Philosopher("P" + i, forks[i], forks[(i + 1) % 5], status[i])).ToArray();
            foreach (var p in phils) p.Start();
            Thread.Sleep(run == 1 ? 3000 : 1000);
            Dispatcher.Instance.Flush();

            if (run == 1)
            {
                Check(neighboursEating == 0, "Philosophen: nie essen zwei Nachbarn gleichzeitig (Mahlzeiten: " + string.Join(",", meals) + ")");
                Check(meals.Sum() > 20, "Philosophen: es wird gegessen");
            }
            else
            {
                Check(status.All(s => s.Text.EndsWith("rechte Gabel")), "Philosophen: Deadlock tritt wie erwartet ein (alle warten auf die rechte Gabel)");
            }

            foreach (var p in phils) p.Stop();
            Thread.Sleep(500);
            Dispatcher.Instance.Flush();
            Check(status.All(s => s.Text.EndsWith("gestoppt")), "Philosophen: Stopp beendet alle Threads" + (run == 2 ? " - auch aus dem Deadlock" : ""));
        }
    }

    // ---------- 4: Drei Raucher ----------
    static void DreiRaucher()
    {
        global::DreiRaucher.Smoker.SmokeTime = 5;
        global::DreiRaucher.Smoker.SmokeVariance = 3;

        TextBox txtTable = new TextBox();
        int emptied = 0, filled = 0, wrongOrder = 0;
        bool empty = true;
        txtTable.Changed = () =>
        {
            bool nowEmpty = txtTable.Text == "leer";
            if (nowEmpty == empty) wrongOrder++;      // muss sich immer abwechseln: gefüllt, leer, gefüllt, ...
            empty = nowEmpty;
            if (nowEmpty) emptied++; else filled++;
        };
        var table = new global::DreiRaucher.Table(txtTable);
        TextBox[] status = { new TextBox(), new TextBox(), new TextBox() };
        var smokers = new[]
        {
            new global::DreiRaucher.Smoker(global::DreiRaucher.Ingredient.Tabak, table, status[0]),
            new global::DreiRaucher.Smoker(global::DreiRaucher.Ingredient.Papier, table, status[1]),
            new global::DreiRaucher.Smoker(global::DreiRaucher.Ingredient.Streichhoelzer, table, status[2]),
        };
        var dealer = new global::DreiRaucher.Dealer(table);
        foreach (var s in smokers) s.Start();
        dealer.Start();
        Thread.Sleep(3000);
        dealer.Stop();
        foreach (var s in smokers) s.Stop();
        Thread.Sleep(500);
        Dispatcher.Instance.Flush();

        // Status am Ende: "gestoppt (N geraucht)"
        int[] smoked = status.Select(s => int.Parse(s.Text.Split('(')[1].Split(' ')[0])).ToArray();
        Check(status.All(s => s.Text.StartsWith("gestoppt")), "Raucher: Stopp beendet alle Raucher");
        Check(smoked.All(n => n > 20), "Raucher: kein Deadlock, alle drei rauchen (" + string.Join(",", smoked) + ")");
        Check(wrongOrder == 0, "Raucher: Tisch wird abwechselnd gefüllt und geleert");
        Check(smoked.Sum() == emptied, "Raucher: jede Zutaten-Kombination wird von genau einem Raucher genommen (" + emptied + ")");
    }

    // ---------- 8: Kreuzung ----------
    static void Kreuzung(string type)
    {
        Label lblAmpel = new Label();
        global::Kreuzung.Crossroad crossroad;
        switch (type)
        {
            case "LargeCrossroad": crossroad = new global::Kreuzung.LargeCrossroad(); break;
            case "AmpelCrossroad": crossroad = new global::Kreuzung.AmpelCrossroad(lblAmpel); break;
            case "SensorAmpelCrossroad": crossroad = new global::Kreuzung.SensorAmpelCrossroad(lblAmpel); break;
            default: crossroad = new global::Kreuzung.Crossroad(); break;
        }

        ListBox[] lstDirections = { new ListBox(), new ListBox(), new ListBox(), new ListBox() };
        ListBox lstCrossroad = new ListBox();
        int maxInside = 0, collisions = 0, crossed = 0;
        lstCrossroad.Items.Changed = () =>
        {
            // läuft im "GUI-Thread" nach jedem Add/Remove
            List<string> inside = lstCrossroad.Items.List.Select(o => (string)((ListBoxItem)o).Content).ToList();
            bool northSouth = inside.Any(s => s.Contains("aus Nord") || s.Contains("aus Sued"));
            bool eastWest = inside.Any(s => s.Contains("aus Ost") || s.Contains("aus West"));
            if (northSouth && eastWest) collisions++;
            if (type == "Crossroad" && inside.Count > 1) collisions++;
            if (inside.Count > maxInside) { maxInside = inside.Count; }
        };

        var cars = new List<global::Kreuzung.Car>();
        for (int i = 1; i <= 14; i++) cars.Add(new global::Kreuzung.Car(i, crossroad, lstDirections, lstCrossroad));
        foreach (var car in cars) car.thread.Start();
        bool allDone = true;
        foreach (var car in cars) { if (car.thread.Join(90000)) crossed++; else allDone = false; }
        crossroad.Stop();
        Dispatcher.Instance.Flush();

        Check(allDone, type + ": alle " + crossed + " Autos kommen über die Kreuzung");
        Check(collisions == 0, type + ": keine Kollision (max. gleichzeitig in der Kreuzung: " + maxInside + ")");
        Check(lstCrossroad.Items.Count == 0 && lstDirections.All(l => l.Items.Count == 0), type + ": am Ende sind alle ListBoxen leer");
    }

    // ---------- 9: Achterbahn ----------
    static void Achterbahn()
    {
        const int n = 7, x = 3, t = 4;
        ListBox listBox1 = new ListBox();
        var wagon = new global::Achterbahn.Wagon(x, t, listBox1, new Label());
        var passengers = Enumerable.Range(1, n).Select(i => new global::Achterbahn.Passenger("Passagier " + i, wagon)).ToArray();
        wagon.thread.Start();
        foreach (var p in passengers) p.thread.Start();
        bool allDone = wagon.thread.Join(90000);
        foreach (var p in passengers) allDone &= p.thread.Join(20000);
        Dispatcher.Instance.Flush();

        List<string> log = listBox1.Items.List.Cast<string>().ToList();
        int rides = 0, onBoard = 0, errors = 0;
        bool riding = false;
        HashSet<string> inWagon = new HashSet<string>();
        foreach (string line in log)
        {
            string name = line.Split(new[] { " st" }, StringSplitOptions.None)[0];
            if (line.Contains("steigt ein")) { if (riding || !inWagon.Add(name)) errors++; onBoard++; }
            else if (line.Contains("steigt aus")) { if (riding || !inWagon.Remove(name)) errors++; onBoard--; }
            else if (line.Contains("stellt sich an")) { if (inWagon.Contains(name)) errors++; }
            else if (line.Contains("fährt los")) { if (onBoard != x) errors++; riding = true; rides++; }
            else if (line.Contains("beendet")) { riding = false; }
        }
        Check(allDone, "Achterbahn: Wagen und alle Passagiere beenden sich");
        Check(rides == t, "Achterbahn: genau " + t + " Fahrten (waren " + rides + ")");
        Check(errors == 0 && onBoard == 0, "Achterbahn: immer genau " + x + " Passagiere, niemand steigt während der Fahrt ein/aus oder stellt sich im Wagen an");
        Check(log.Count(l => l.Contains("geht nach Hause")) == n, "Achterbahn: alle " + n + " Passagiere gehen am Ende nach Hause");
    }
}
