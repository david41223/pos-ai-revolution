using System;
using System.Threading;

namespace Achterbahn
{
    public class Passenger
    {
        public Thread thread;

        private string name;
        private Wagon wagon;
        private Random rnd = new Random();

        public Passenger(string name, Wagon wagon)
        {
            this.name = name;
            this.wagon = wagon;
            thread = new Thread(Run);
            thread.IsBackground = true;
        }

        // Thread-Methode
        private void Run()
        {
            while (true)
            {
                Thread.Sleep(rnd.Next(500, 3000));       // wandert durch den Vergnügungspark
                wagon.Log(name + " stellt sich an");
                if (!wagon.Ride(name))                   // blockiert bis nach der Fahrt
                {
                    break;                               // Achterbahn abgeschaltet -> Schleife verlassen
                }
            }
            wagon.Log(name + " geht nach Hause");
        }
    }
}
