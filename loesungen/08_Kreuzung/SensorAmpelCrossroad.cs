using System.Threading;
using System.Windows.Controls;

namespace Kreuzung
{
    // Sensor-Ampel: Nord/Süd hat Dauergrün (mindestens 3 s). Erst wenn ein Auto aus Ost oder West
    // wartet, wird umgeschaltet.
    // Erbt von AmpelCrossroad (und damit auch von Crossroad), damit SetAmpel/IsGreen/Stop
    // nicht noch einmal geschrieben werden müssen. Nur der Ablauf der Ampel und cross sind anders.
    public class SensorAmpelCrossroad : AmpelCrossroad
    {
        private int waitingEastWest = 0;     // der "Sensor": Anzahl wartender Autos aus Ost/West

        public SensorAmpelCrossroad(Label lblAmpel) : base(lblAmpel)   // ruft den Konstruktor der Basisklasse auf
        {
        }

        protected override void Ampel()
        {
            try
            {
                while (running)
                {
                    SetAmpel(true, false, "Nord/Süd GRÜN - Ost/West rot (wartet auf Sensor)");
                    Thread.Sleep(3000);                  // mindestens 3 s Grün

                    lock (lockObj)
                    {
                        while (waitingEastWest == 0)     // kein Auto aus Ost/West -> Nord/Süd bleibt grün
                        {
                            Monitor.Wait(lockObj);
                        }
                    }

                    SetAmpel(false, false, "alle ROT (Kreuzung wird geräumt)");
                    Thread.Sleep(2000);
                    SetAmpel(false, true, "Ost/West GRÜN - Nord/Süd rot");
                    Thread.Sleep(3000);
                    SetAmpel(false, false, "alle ROT (Kreuzung wird geräumt)");
                    Thread.Sleep(2000);
                }
            }
            catch (ThreadInterruptedException)
            {
                // Stop() wurde aufgerufen
            }
        }

        public override void cross(Car car)
        {
            lock (lockObj)
            {
                if (!car.IsNorthSouth)
                {
                    waitingEastWest++;                   // Sensor auslösen ...
                    Monitor.PulseAll(lockObj);           // ... und die Ampel wecken
                }
                while (!IsGreen(car))
                {
                    Monitor.Wait(lockObj);
                }
                if (!car.IsNorthSouth)
                {
                    waitingEastWest--;
                }
            }
            DriveOver(car);
        }
    }
}
