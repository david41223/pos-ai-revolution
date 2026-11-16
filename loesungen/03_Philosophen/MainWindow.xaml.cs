using System.Windows;
using System.Windows.Controls;

namespace Philosophen
{
    public partial class MainWindow : Window
    {
        private Philosopher[] philosophers;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            // 1) Eingaben lesen und prüfen (int.Parse würde bei "abc" oder leerem Feld abstürzen)
            int thinkTime, thinkVariance, eatTime, eatVariance, forkTime;
            if (!int.TryParse(txtThinkTime.Text, out thinkTime) ||
                !int.TryParse(txtThinkVariance.Text, out thinkVariance) ||
                !int.TryParse(txtEatTime.Text, out eatTime) ||
                !int.TryParse(txtEatVariance.Text, out eatVariance) ||
                !int.TryParse(txtForkTime.Text, out forkTime) ||
                thinkTime < 0 || thinkVariance < 0 || eatTime < 0 || eatVariance < 0 || forkTime < 0)
            {
                MessageBox.Show("Bitte bei allen Zeiten eine ganze Zahl ab 0 eingeben!");
                return;
            }
            Philosopher.ThinkTime = thinkTime;
            Philosopher.ThinkVariance = thinkVariance;
            Philosopher.EatTime = eatTime;
            Philosopher.EatVariance = eatVariance;
            Philosopher.ForkTime = forkTime;

            // 2) Controls in Arrays -> eine Schleife statt fünfmal derselbe Code
            TextBox[] names = { txtName1, txtName2, txtName3, txtName4, txtName5 };
            TextBox[] status = { txtStatus1, txtStatus2, txtStatus3, txtStatus4, txtStatus5 };

            // 3) 5 Gabeln, 5 Philosophen. Philosoph i: links Gabel i, rechts Gabel i+1 (der letzte wieder Gabel 0)
            Fork[] forks = new Fork[5];
            for (int i = 0; i < 5; i++)
            {
                forks[i] = new Fork();
            }
            philosophers = new Philosopher[5];
            for (int i = 0; i < 5; i++)
            {
                philosophers[i] = new Philosopher(names[i].Text, forks[i], forks[(i + 1) % 5], status[i]);
            }

            // 4) alle starten
            foreach (Philosopher p in philosophers)
            {
                p.Start();
            }
            btnStart.IsEnabled = false;
            btnStop.IsEnabled = true;
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            foreach (Philosopher p in philosophers)
            {
                p.Stop();
            }
            btnStart.IsEnabled = true;
            btnStop.IsEnabled = false;
        }
    }
}
