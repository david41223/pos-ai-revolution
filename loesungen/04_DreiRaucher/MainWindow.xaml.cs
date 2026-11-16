using System.Windows;

namespace DreiRaucher
{
    public partial class MainWindow : Window
    {
        private Smoker[] smokers;
        private Dealer dealer;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            int smokeTime, smokeVariance;
            if (!int.TryParse(txtSmokeTime.Text, out smokeTime) ||
                !int.TryParse(txtSmokeVariance.Text, out smokeVariance) ||
                smokeTime < 0 || smokeVariance < 0)
            {
                MessageBox.Show("Bitte bei beiden Zeiten eine ganze Zahl ab 0 eingeben!");
                return;
            }
            Smoker.SmokeTime = smokeTime;
            Smoker.SmokeVariance = smokeVariance;

            // EIN Tisch, den sich alle teilen
            Table table = new Table(txtTable);

            smokers = new Smoker[3];
            smokers[0] = new Smoker(Ingredient.Tabak, table, txtSmokerA);
            smokers[1] = new Smoker(Ingredient.Papier, table, txtSmokerB);
            smokers[2] = new Smoker(Ingredient.Streichhoelzer, table, txtSmokerC);
            dealer = new Dealer(table);

            foreach (Smoker s in smokers)
            {
                s.Start();
            }
            dealer.Start();

            btnStart.IsEnabled = false;
            btnStop.IsEnabled = true;
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            dealer.Stop();
            foreach (Smoker s in smokers)
            {
                s.Stop();
            }
            btnStart.IsEnabled = true;
            btnStop.IsEnabled = false;
        }
    }
}
