using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Kreuzung
{
    public partial class MainWindow : Window
    {
        private int nextId = 1;      // fortlaufende ID, auch über mehrere Starts hinweg

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            int count;
            if (!int.TryParse(txtCount.Text, out count) || count < 1)
            {
                MessageBox.Show("Bitte eine Anzahl ab 1 eingeben!");
                return;
            }

            // EINE Kreuzung für alle Autos. Die Variable hat den Typ der Basisklasse,
            // das Objekt darin kann jede abgeleitete Kreuzung sein.
            Crossroad crossroad;
            switch (cmbCrossroad.SelectedIndex)
            {
                case 1:
                    crossroad = new LargeCrossroad();
                    lblAmpel.Content = "Ampel: keine";
                    break;
                case 2:
                    crossroad = new AmpelCrossroad(lblAmpel);
                    break;
                case 3:
                    crossroad = new SensorAmpelCrossroad(lblAmpel);
                    break;
                default:
                    crossroad = new Crossroad();
                    lblAmpel.Content = "Ampel: keine";
                    break;
            }

            // Reihenfolge wie im enum Direction: Nord, Sued, Ost, West
            ListBox[] lstDirections = { lstNord, lstSued, lstOst, lstWest };

            // erst alle Autos erzeugen, dann alle starten
            Car[] cars = new Car[count];
            for (int i = 0; i < count; i++)
            {
                cars[i] = new Car(nextId, crossroad, lstDirections, lstCrossroad);
                nextId++;
            }
            foreach (Car car in cars)
            {
                car.thread.Start();
            }
            btnStart.IsEnabled = false;

            // Auf das Ende aller Autos warten - aber NICHT hier im GUI-Thread (Join würde das Fenster einfrieren),
            // sondern in einem eigenen Thread.
            Thread waiter = new Thread(() =>
            {
                foreach (Car car in cars)
                {
                    car.thread.Join();
                }
                crossroad.Stop();        // Ampel-Thread beenden
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    lblAmpel.Content = "Ampel: -";
                    btnStart.IsEnabled = true;
                }));
            });
            waiter.IsBackground = true;
            waiter.Start();
        }
    }
}
