using System;
using System.Threading;

namespace DreiRaucher
{
    public class Dealer
    {
        public bool Running { get; set; }

        private Table table;
        private Thread thread;
        private Random rnd = new Random();

        public Dealer(Table table)
        {
            this.table = table;
        }

        public void Start()
        {
            Running = true;
            thread = new Thread(Deal);
            thread.IsBackground = true;
            thread.Start();
        }

        public void Stop()
        {
            Running = false;
            thread.Interrupt();
        }

        private void Deal()
        {
            try
            {
                while (Running)
                {
                    // zwei von drei Zutaten = eine zufällige weglassen
                    int skip = rnd.Next(3);                              // 0, 1 oder 2
                    Ingredient a = (Ingredient)((skip + 1) % 3);         // int -> enum
                    Ingredient b = (Ingredient)((skip + 2) % 3);
                    table.Put(a, b);                                     // wartet, bis der Tisch leer ist
                }
            }
            catch (ThreadInterruptedException)
            {
                // Stopp gedrückt
            }
        }
    }
}
