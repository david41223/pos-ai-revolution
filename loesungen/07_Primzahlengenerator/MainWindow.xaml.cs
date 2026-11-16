using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Primzahlengenerator
{
    public partial class MainWindow : Window
    {
        private int running = 0;        // Anzahl laufender Berechnungen - wird NUR im GUI-Thread verändert -> kein lock nötig
        private string imageFolder;     // hier landen die heruntergeladenen Bilder

        public MainWindow()
        {
            InitializeComponent();

            imageFolder = Path.GetFullPath("images");
            Directory.CreateDirectory(imageFolder);

            cmbImages.Items.Add("Standardbild");                       // Index 0 = das mitgelieferte loading.png
            foreach (string file in Directory.GetFiles(imageFolder))   // Bilder von früheren Programmstarts
            {
                cmbImages.Items.Add(Path.GetFileName(file));
            }
            cmbImages.SelectedIndex = 0;
        }

        // ---------- Berechnung im ThreadPool ----------

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            int n;
            if (!int.TryParse(txtNumber.Text, out n) || n < 1)
            {
                MessageBox.Show("Bitte eine ganze Zahl ab 1 eingeben!");
                return;
            }

            if (running == 0)       // erste laufende Berechnung -> Animation starten
            {
                image1.Visibility = Visibility.Visible;
                Storyboard r = (Storyboard)FindResource("loadingRotation");
                r.Begin(this, true);
            }
            running++;

            ThreadPool.QueueUserWorkItem(new WaitCallback(Worker), n);
        }

        // läuft in einem Thread des ThreadPools
        private void Worker(object a)
        {
            int n = (int)a;
            int prim = Prim(n);

            // Ergebnis anzeigen -> zurück in den GUI-Thread
            Dispatcher.BeginInvoke(new Action(() =>
            {
                listBox1.Items.Add("Die " + n + ". Primzahl ist " + prim);
                running--;
                if (running == 0)   // alle Berechnungen fertig -> Animation beenden
                {
                    Storyboard r = (Storyboard)FindResource("loadingRotation");
                    r.Stop(this);
                    image1.Visibility = Visibility.Hidden;
                }
            }));
        }

        // Berechnung aus dem Beispiel "Primzahlberechnung": läuft, bis die n-te Primzahl gefunden ist
        private static int Prim(int number)
        {
            List<int> prims = new List<int>();
            int i = 5;
            prims.Add(2);
            prims.Add(3);
            while (prims.Count < number)
            {
                int maxTeiler = (int)Math.Sqrt(i) + 1;
                int j = 0;
                while (true)
                {
                    int n = prims[j];
                    int rest = (i % n);
                    if (rest == 0)
                        break; //keine Primzahl
                    if (n >= maxTeiler)
                    {
                        prims.Add(i);
                        break;
                    }
                    ++j;
                }
                i += 2;
            }
            return prims[number - 1];
        }

        // ---------- Bilder ----------

        private void btnDownload_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Uri uri = new Uri(txtUrl.Text);                           // wirft eine Exception bei ungültiger URL
                string fileName = Path.GetFileName(uri.AbsolutePath);     // z.B. "spinner.png"
                string extension = Path.GetExtension(fileName).ToLower();
                if (extension != ".png" && extension != ".jpg" && extension != ".jpeg" && extension != ".gif" && extension != ".bmp")
                {
                    MessageBox.Show("Die URL zeigt nicht auf ein Bild (.png, .jpg, .gif, .bmp).");
                    return;
                }

#pragma warning disable SYSLIB0014   // WebClient ist veraltet, die Angabe verlangt ihn aber
                WebClient client = new WebClient();
#pragma warning restore SYSLIB0014
                client.DownloadFile(txtUrl.Text, Path.Combine(imageFolder, fileName));

                if (!cmbImages.Items.Contains(fileName))
                {
                    cmbImages.Items.Add(fileName);
                }
                cmbImages.SelectedItem = fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Download fehlgeschlagen: " + ex.Message);
            }
        }

        private void cmbImages_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (cmbImages.SelectedIndex == 0)
                {
                    // mitgeliefertes Bild (im Projekt als "Resource" eingebunden)
                    image1.Source = new BitmapImage(new Uri("pack://application:,,,/loading.png"));
                }
                else if (cmbImages.SelectedIndex > 0)
                {
                    string file = Path.Combine(imageFolder, (string)cmbImages.SelectedItem);
                    image1.Source = new BitmapImage(new Uri(file));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bild kann nicht angezeigt werden: " + ex.Message);
            }
        }
    }
}
