using System;
using System.Threading;
using System.Windows.Controls;

namespace Achterbahn
{
    public enum WagonState { Einsteigen, Fahrt, Aussteigen, Abgeschaltet }

    // Der Wagen ist ein eigener Thread UND die gemeinsame Ressource der Passagiere.
    // Alle Regeln der Angabe hängen an "state" und "onBoard", beide sind durch lockObj geschützt.
    public class Wagon
    {
        public Thread thread;

        private int seats;                   // x Plätze
        private int rides;                   // t Fahrten
        private int onBoard = 0;             // Passagiere im Wagen
        private WagonState state = WagonState.Aussteigen;   // vor dem Start darf noch niemand einsteigen
        private object lockObj = new object();
        private ListBox listBox1;
        private Label lblStatus;

        public Wagon(int seats, int rides, ListBox listBox1, Label lblStatus)
        {
            this.seats = seats;
            this.rides = rides;
            this.listBox1 = listBox1;
            this.lblStatus = lblStatus;
            thread = new Thread(Run);
            thread.IsBackground = true;
        }

        // Thread-Methode des Wagens
        private void Run()
        {
            for (int ride = 1; ride <= rides; ride++)
            {
                lock (lockObj)
                {
                    state = WagonState.Einsteigen;
                    Log("--- Fahrt " + ride + " von " + rides + ": bitte einsteigen ---");
                    Monitor.PulseAll(lockObj);           // wartende Passagiere wecken
                    while (onBoard < seats)              // fährt nur voll besetzt
                    {
                        Monitor.Wait(lockObj);
                    }
                    state = WagonState.Fahrt;            // ab jetzt kann niemand ein- oder aussteigen
                    Log("Wagen fährt los mit " + onBoard + " Passagieren");
                }

                Thread.Sleep(2000);                      // die Fahrt - OHNE lock, sonst könnte sich niemand anstellen

                lock (lockObj)
                {
                    state = WagonState.Aussteigen;
                    Log("Fahrt " + ride + " beendet: bitte aussteigen");
                    Monitor.PulseAll(lockObj);           // die Mitfahrer wecken
                    while (onBoard > 0)                  // warten, bis alle draußen sind
                    {
                        Monitor.Wait(lockObj);
                    }
                }
            }

            lock (lockObj)
            {
                state = WagonState.Abgeschaltet;
                Log("--- Wagen ist abgeschaltet ---");
                Monitor.PulseAll(lockObj);               // wer noch ansteht, soll nach Hause gehen
            }
        }

        // Wird vom Passagier-Thread aufgerufen: anstellen, einsteigen, mitfahren, aussteigen.
        // Kehrt erst NACH der Fahrt zurück -> ein Passagier kann sich während der Fahrt nicht nochmal anstellen.
        // Rückgabe false: Die Achterbahn ist abgeschaltet.
        public bool Ride(string name)
        {
            lock (lockObj)
            {
                // anstellen: warten, bis eingestiegen werden darf UND ein Platz frei ist
                while (state != WagonState.Abgeschaltet && (state != WagonState.Einsteigen || onBoard == seats))
                {
                    Monitor.Wait(lockObj);
                }
                if (state == WagonState.Abgeschaltet)
                {
                    return false;
                }

                onBoard++;
                Log(name + " steigt ein (" + onBoard + "/" + seats + ")");
                Monitor.PulseAll(lockObj);               // Wagen wecken: vielleicht ist er jetzt voll

                // mitfahren: sitzen bleiben, bis der Wagen "Aussteigen" meldet
                while (state != WagonState.Aussteigen)
                {
                    Monitor.Wait(lockObj);
                }

                onBoard--;
                Log(name + " steigt aus");
                Monitor.PulseAll(lockObj);               // Wagen wecken: vielleicht ist er jetzt leer
                return true;
            }
        }

        // darf aus jedem Thread aufgerufen werden
        public void Log(string text)
        {
            string status;
            lock (lockObj)       // state und onBoard nur mit lock lesen (lock im lock desselben Threads ist erlaubt)
            {
                status = "Wagen: " + state + ", besetzt: " + onBoard + "/" + seats;
            }
            listBox1.Dispatcher.BeginInvoke(new Action(() =>
            {
                // Code aus der Angabe: neue Zeile + automatisch nach unten scrollen
                listBox1.Items.Add(text);
                listBox1.Items.MoveCurrentToLast();
                listBox1.ScrollIntoView(listBox1.Items.CurrentItem);
                lblStatus.Content = status;
            }));
        }
    }
}
