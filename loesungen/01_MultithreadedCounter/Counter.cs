using System;
using System.Threading;

namespace MultithreadedCounter
{
    class Counter
    {
        private int counter = 0;                 // die gemeinsame Variable aller Threads
        private int increments;                  // wie oft jeder Thread erhöht
        private bool useLock;
        private object lockObj = new object();   // "Schlüssel" für lock
        private Thread[] threads;

        public Counter(int threadCount, int increments, bool useLock)
        {
            this.increments = increments;
            this.useLock = useLock;

            // Threads nur ERZEUGEN, noch nicht starten
            threads = new Thread[threadCount];
            for (int i = 0; i < threadCount; i++)
            {
                threads[i] = new Thread(new ParameterizedThreadStart(Count));
            }
        }

        public void Run()
        {
            // eigene Schleife nur zum Starten -> alle laufen möglichst gleichzeitig los
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Start(i + 2);         // ID beginnt bei 2, wird als object übergeben
            }

            // warten, bis alle fertig sind - erst dann stimmt das Endergebnis
            foreach (Thread t in threads)
            {
                t.Join();
            }

            Console.WriteLine("Erwartet: {0}   Tatsächlich: {1}", threads.Length * increments, counter);
        }

        // Thread-Methode: Parameter muss vom Typ object sein
        private void Count(object o)
        {
            int id = (int)o;
            for (int i = 0; i < increments; i++)
            {
                if (useLock)
                {
                    lock (lockObj)               // immer nur EIN Thread gleichzeitig in diesem Block
                    {
                        Increment(id);
                    }
                }
                else
                {
                    Increment(id);               // ohne Schutz -> Race Condition
                }
            }
        }

        private void Increment(int id)
        {
            counter++;
            if (counter % id == 0)
            {
                Console.WriteLine("ID: {0,3} Counter: {1,8} Modulo: {2}", id, counter, counter % id);
            }
        }
    }
}
