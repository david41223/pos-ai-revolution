using System.Threading;

namespace Kreuzung
{
    // Kleine Kreuzung: immer nur EIN Auto gleichzeitig
    public class Crossroad
    {
        protected object lockObj = new object();   // protected: auch die abgeleiteten Klassen dürfen es benutzen
        protected int crossTime = 1000;            // Fahrt über die Kreuzung dauert für alle gleich lang

        // virtual: abgeleitete Klassen dürfen diese Methode überschreiben
        public virtual void cross(Car car)
        {
            lock (lockObj)                          // das nächste Auto wartet hier, bis die Kreuzung frei ist
            {
                DriveOver(car);
            }
        }

        // die eigentliche Fahrt - für alle Kreuzungsarten gleich
        protected void DriveOver(Car car)
        {
            car.Enter();
            Thread.Sleep(crossTime);
            car.Leave();
        }

        // nur Kreuzungen mit Ampel-Thread haben hier etwas zu tun
        public virtual void Stop()
        {
        }
    }
}
