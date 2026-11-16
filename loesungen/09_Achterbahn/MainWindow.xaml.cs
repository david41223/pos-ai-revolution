using System;
using System.Threading;
using System.Windows;

namespace Achterbahn
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            int n, x, t;
            if (!int.TryParse(txtPassengers.Text, out n) ||
                !int.TryParse(txtSeats.Text, out x) ||
                !int.TryParse(txtRides.Text, out t) ||
                x < 1 || t < 1)
            {
                MessageBox.Show("Bitte überall eine ganze Zahl ab 1 eingeben!");
                return;
            }
            if (x >= n)
            {
                // sonst wird der Wagen nie voll und fährt nie los
                MessageBox.Show("Es muss mehr Passagiere als Plätze geben (x < n)!");
                return;
            }

            listBox1.Items.Clear();
            btnStart.IsEnabled = false;

            // EIN Wagen, den sich alle Passagiere teilen
            Wagon wagon = new Wagon(x, t, listBox1, lblStatus);
            Passenger[] passengers = new Passenger[n];
            for (int i = 0; i < n; i++)
            {
                passengers[i] = new Passenger("Passagier " + (i + 1), wagon);
            }

            wagon.thread.Start();
            foreach (Passenger p in passengers)
            {
                p.thread.Start();
            }

            // Start-Button erst wieder freigeben, wenn alle Threads fertig sind.
            // Join NICHT im GUI-Thread (Fenster würde einfrieren), sondern in einem eigenen Thread.
            Thread waiter = new Thread(() =>
            {
                wagon.thread.Join();
                foreach (Passenger p in passengers)
                {
                    p.thread.Join();
                }
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    btnStart.IsEnabled = true;
                }));
            });
            waiter.IsBackground = true;
            waiter.Start();
        }
    }
}
