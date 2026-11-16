using System;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kreuzung
{
    public enum Direction { Nord, Sued, Ost, West }

    public class Car
    {
        // static: EIN Zufallsgenerator für alle Autos. Er wird nur im Konstruktor benutzt,
        // und alle Konstruktoren laufen im GUI-Thread (Button-Handler) -> kein lock nötig.
        private static Random rnd = new Random();

        // Namen wie in der Angabe: id, direction, drive
        public int id;
        public Direction direction;
        public string status = "fährt zur Kreuzung";
        public Thread thread;

        private int driveTime;               // 1000 bis 10000 ms bis zur Kreuzung
        private Crossroad crossroad;
        private ListBox lstDirection;        // ListBox der eigenen Richtung
        private ListBox lstCrossroad;        // ListBox der Kreuzung
        private ListBoxItem item;            // die Zeile dieses Autos (hat Text UND Hintergrundfarbe)

        public Car(int id, Crossroad crossroad, ListBox[] lstDirections, ListBox lstCrossroad)
        {
            this.id = id;
            this.crossroad = crossroad;
            this.lstCrossroad = lstCrossroad;

            direction = (Direction)rnd.Next(4);              // 0..3 -> Nord, Sued, Ost, West
            lstDirection = lstDirections[(int)direction];    // gleiche Reihenfolge wie im enum
            driveTime = rnd.Next(1000, 10001);

            // GUI-Objekte müssen im GUI-Thread erzeugt werden - hier sind wir noch im Button-Handler
            item = new ListBoxItem();
            item.Content = ToString();
            lstDirection.Items.Add(item);

            thread = new Thread(drive);
            thread.IsBackground = true;
        }

        // true: Nord oder Süd, false: Ost oder West
        public bool IsNorthSouth
        {
            get { return direction == Direction.Nord || direction == Direction.Sued; }
        }

        public override string ToString()
        {
            return "Auto " + id + " aus " + direction + ": " + status;
        }

        // Thread-Methode
        public void drive()
        {
            Thread.Sleep(driveTime);
            SetStatus("wartet", Brushes.Red);
            crossroad.cross(this);               // blockiert, bis das Auto drüben ist
        }

        // wird von der Kreuzung aufgerufen, wenn das Auto einfahren darf
        public void Enter()
        {
            SetStatus("quert die Kreuzung", Brushes.LightGreen);
            item.Dispatcher.BeginInvoke(new Action(() =>
            {
                lstDirection.Items.Remove(item);
                lstCrossroad.Items.Add(item);
            }));
        }

        // wird von der Kreuzung aufgerufen, wenn das Auto die Kreuzung verlässt
        public void Leave()
        {
            item.Dispatcher.BeginInvoke(new Action(() =>
            {
                lstCrossroad.Items.Remove(item);
            }));
        }

        private void SetStatus(string status, Brush color)
        {
            this.status = status;
            string text = ToString();            // Text JETZT bauen, nicht erst später im GUI-Thread
            item.Dispatcher.BeginInvoke(new Action(() =>
            {
                item.Content = text;
                item.Background = color;
            }));
        }
    }
}
