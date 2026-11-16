using System;

namespace MultithreadedCounter
{
    class Program
    {
        static void Main(string[] args)
        {
            // Feste Werte - einfach hier ändern und mit F5 neu starten
            int threadCount = 3;        // Anzahl der Threads (mindestens 3)
            int increments = 50000;     // wie oft jeder Thread den Counter erhöht
            bool useLock = false;       // false: Race Condition sichtbar, true: mit lock abgesichert

            Counter c = new Counter(threadCount, increments, useLock);
            c.Run();
        }
    }
}
