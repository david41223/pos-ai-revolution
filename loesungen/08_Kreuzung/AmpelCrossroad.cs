using System;
using System.Threading;
using System.Windows.Controls;

namespace Kreuzung
{
    // Kreuzung mit Ampel: Die Ampel ist ein eigener Thread und gibt die Achsen abwechselnd frei.
    // "Signal" = Monitor.Wait (Auto wartet auf Grün) + Monitor.PulseAll (Ampel schaltet um).
    public class AmpelCrossroad : Crossroad
    {
        protected bool greenNorthSouth = false;
        protected bool greenEastWest = false;
        protected bool running = true;

        private Thread ampelThread;
        private Label lblAmpel;

        public AmpelCrossroad(Label lblAmpel)
        {
            this.lblAmpel = lblAmpel;
            ampelThread = new Thread(Ampel);
            ampelThread.IsBackground = true;
            ampelThread.Start();
        }

        // Thread-Methode der Ampel (virtual: die Sensor-Ampel schaltet anders)
        protected virtual void Ampel()
        {
            try
            {
                while (running)
                {
                    SetAmpel(true, false, "Nord/Süd GRÜN - Ost/West rot");
                    Thread.Sleep(3000);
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

        protected void SetAmpel(bool northSouth, bool eastWest, string text)
        {
            lock (lockObj)
            {
                greenNorthSouth = northSouth;
                greenEastWest = eastWest;
                Monitor.PulseAll(lockObj);       // Signal an alle wartenden Autos: "Ampel hat umgeschaltet"
            }
            lblAmpel.Dispatcher.BeginInvoke(new Action(() =>
            {
                lblAmpel.Content = text;
            }));
        }

        protected bool IsGreen(Car car)
        {
            if (car.IsNorthSouth)
            {
                return greenNorthSouth;
            }
            return greenEastWest;
        }

        public override void cross(Car car)
        {
            lock (lockObj)
            {
                while (!IsGreen(car))
                {
                    Monitor.Wait(lockObj);       // auf das Signal der Ampel warten
                }
            }
            // Bei Grün dürfen mehrere Autos derselben Achse gleichzeitig fahren.
            // Wer in der letzten Sekunde einfährt, ist nach 1 s drüben - dafür sind die 2 s "alle rot" da.
            DriveOver(car);
        }

        public override void Stop()
        {
            running = false;
            ampelThread.Interrupt();
        }
    }
}
