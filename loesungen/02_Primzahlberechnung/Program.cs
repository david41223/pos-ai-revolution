using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Primzahlen
{
    // Ein Worker = ein Thread + seine eigenen Ergebnisse.
    // Jeder Thread schreibt nur in SEIN Objekt -> kein lock nötig.
    class PrimWorker
    {
        private int start;
        private int step;
        private int max;
        private List<int> basePrims;     // wird von allen nur GELESEN -> kein lock nötig

        public int Number = 0;           // gefundene Primzahlen
        public int MaxPrim = 0;          // höchste gefundene Primzahl
        public Thread Thread;

        public PrimWorker(int start, int step, int max, List<int> basePrims)
        {
            this.start = start;
            this.step = step;
            this.max = max;
            this.basePrims = basePrims;
            Thread = new Thread(Run);
        }

        private void Run()
        {
            // lokale Variablen gehören nur diesem Thread
            int number = 0;
            int maxPrim = 0;

            for (int i = start; i < max; i += step)
            {
                bool isPrim = true;
                for (int j = 0; j < basePrims.Count; j++)
                {
                    int n = basePrims[j];
                    if ((long)n * n > i)
                        break;              // kein Teiler bis Wurzel(i) -> Primzahl
                    if (i % n == 0)
                    {
                        isPrim = false;     // keine Primzahl
                        break;
                    }
                }
                if (isPrim)
                {
                    ++number;
                    maxPrim = i;
                }
            }

            // Ergebnis erst am Ende ins Objekt schreiben
            Number = number;
            MaxPrim = maxPrim;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Feste Werte - einfach hier ändern und mit F5 neu starten
            int[] maxValues = { 100000, 200000, 400000, 1600000, 6400000, 25600000 };   // Höchstwerte
            int[] threadCounts = { 2, 4, Environment.ProcessorCount };                  // letzter Wert = Prozessoren des Systems

            // Kopfzeile der Vergleichstabelle
            Console.Write("{0,-14} {1,-16} {2,-12}", "max Primzahl", "nr. Primzahlen", "1 Thread");
            foreach (int threadCount in threadCounts)
            {
                Console.Write(" {0,-12}", threadCount + " Threads");
            }
            Console.WriteLine();

            Stopwatch watch = new Stopwatch();
            foreach (int max in maxValues)
            {
                // ---------- Original: ein Thread ----------
                int maxPrim = 0;
                int number = 0;
                int tests = 0;
                watch.Restart();
                Prim(max, out maxPrim, out number, out tests);
                watch.Stop();
                Console.Write("{0,-14} {1,-16} {2,-12}", max, number, watch.ElapsedMilliseconds + "ms");

                // ---------- Multithreaded ----------
                foreach (int threadCount in threadCounts)
                {
                    int multiMaxPrim, multiNumber;
                    watch.Restart();
                    PrimMulti(max, threadCount, out multiMaxPrim, out multiNumber);
                    watch.Stop();
                    Console.Write(" {0,-12}", watch.ElapsedMilliseconds + "ms");

                    if (multiNumber != number || multiMaxPrim != maxPrim)
                    {
                        Console.Write(" FEHLER: anderes Ergebnis als mit einem Thread! ");
                    }
                }
                Console.WriteLine();
            }
        }

        // Multithreaded-Version: gleiche Ergebnisse wie Prim, aber auf threadCount Threads verteilt
        private static void PrimMulti(int max, int threadCount, out int maxPrim, out int number)
        {
            // Teiler-Liste: alle Primzahlen bis Wurzel(max). Das geht schnell und passiert in einem Thread.
            int baseTests;
            List<int> basePrims = PrimList((int)Math.Sqrt(max) + 2, out baseTests);

            // Die ungeraden Zahlen ab 5 reihum verteilen:
            // bei 2 Threads testet Thread 0 -> 5, 9, 13, ...  und Thread 1 -> 7, 11, 15, ...
            // So bekommt jeder Thread gleich viele kleine UND große (= teure) Zahlen.
            PrimWorker[] workers = new PrimWorker[threadCount];
            for (int k = 0; k < threadCount; k++)
            {
                workers[k] = new PrimWorker(5 + 2 * k, 2 * threadCount, max, basePrims);
            }
            foreach (PrimWorker w in workers)
            {
                w.Thread.Start();
            }
            foreach (PrimWorker w in workers)
            {
                w.Thread.Join();          // ohne Join würden wir die Zeit zu früh stoppen
            }

            // Ergebnisse einsammeln - alle Threads sind fertig, also gefahrlos
            number = 2;                   // 2 und 3 sind immer dabei
            maxPrim = 3;
            foreach (PrimWorker w in workers)
            {
                number += w.Number;
                if (w.MaxPrim > maxPrim)
                    maxPrim = w.MaxPrim;
            }
        }

        // Originalcode der Angabe - nur die Liste wird jetzt zurückgegeben
        private static List<int> PrimList(int max, out int tests)
        {
            List<int> prims = new List<int>();
            int i = 5;
            tests = 0;
            prims.Add(2);
            prims.Add(3);
            while (i < max)
            {
                int maxTeiler = (int)Math.Sqrt(i) + 1;
                int j = 0;
                while (true)
                {
                    int n = prims[j];
                    int rest = (i % n);
                    ++tests;
                    if (rest == 0)
                        break; //keine Primzahl
                    if (n >= maxTeiler)
                    {
                        prims.Add(i);
                        break;
                    }
                    ++j;
                }
                i += 2;
            }
            return prims;
        }

        private static void Prim(int max, out int maxPrim, out int number, out int tests)
        {
            List<int> prims = PrimList(max, out tests);
            number = prims.Count;
            maxPrim = prims[number - 1];
        }
    }
}
