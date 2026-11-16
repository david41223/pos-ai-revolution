using System.Threading;

namespace Kreuzung
{
    // Mehrere Spuren: beliebig viele Autos aus Nord/Süd ODER aus Ost/West gleichzeitig,
    // aber nie aus beiden Achsen zugleich.
    public class LargeCrossroad : Crossroad
    {
        private int northSouthInside = 0;    // Autos, die gerade in Nord/Süd-Richtung queren
        private int eastWestInside = 0;

        public override void cross(Car car)
        {
            // 1) Einfahren: warten, solange Autos der ANDEREN Achse in der Kreuzung sind
            lock (lockObj)
            {
                if (car.IsNorthSouth)
                {
                    while (eastWestInside > 0)
                    {
                        Monitor.Wait(lockObj);
                    }
                    northSouthInside++;
                }
                else
                {
                    while (northSouthInside > 0)
                    {
                        Monitor.Wait(lockObj);
                    }
                    eastWestInside++;
                }
            }

            // 2) Fahren - AUSSERHALB des lock, sonst könnte wieder nur ein Auto gleichzeitig fahren
            DriveOver(car);

            // 3) Ausfahren: Zähler zurück und alle Wartenden wecken
            lock (lockObj)
            {
                if (car.IsNorthSouth)
                {
                    northSouthInside--;
                }
                else
                {
                    eastWestInside--;
                }
                Monitor.PulseAll(lockObj);
            }
        }
    }
}
