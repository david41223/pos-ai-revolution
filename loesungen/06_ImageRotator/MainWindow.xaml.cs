using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace ImageRotator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnFolder_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog();     // erst ab .NET 8
            if (dialog.ShowDialog() == true)                      // true = Benutzer hat OK gedrückt
            {
                txtFolder.Text = dialog.FolderName;
            }
        }

        private void sldQuality_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            lblQuality.Content = (int)sldQuality.Value;
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            string folder = txtFolder.Text;
            if (!Directory.Exists(folder))
            {
                MessageBox.Show("Diesen Ordner gibt es nicht!");
                return;
            }

            // 1) alle Bilder des Ordners sammeln
            List<string> files = new List<string>();
            foreach (string file in Directory.GetFiles(folder))
            {
                string extension = Path.GetExtension(file).ToLower();
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp")
                {
                    files.Add(file);
                }
            }
            if (files.Count == 0)
            {
                MessageBox.Show("In diesem Ordner sind keine Bilder.");
                return;
            }

            // 2) neuer Ordner für die Ergebnisse
            string saveFolder = Path.Combine(folder, "converted");
            Directory.CreateDirectory(saveFolder);                // kein Fehler, wenn es ihn schon gibt

            // 3) Fortschrittsbalken: ein Schritt pro Bild
            progressBar1.Maximum = files.Count;
            progressBar1.Value = 0;
            lblStatus.Content = "0 von " + files.Count + " Bildern";
            btnStart.IsEnabled = false;

            // 4) pro Bild ein Datenobjekt + ein Auftrag für den ThreadPool
            foreach (string file in files)
            {
                ImageData data = new ImageData();
                data.LoadPath = file;
                data.SavePath = Path.Combine(saveFolder, Path.GetFileName(file) + ".jpg");
                data.FlipHorizontal = chkFlipHorizontal.IsChecked == true;
                data.FlipVertical = chkFlipVertical.IsChecked == true;
                data.Rotation = (Rotation)cmbRotation.SelectedIndex;   // Index 0..3 = Rotate0, Rotate90, Rotate180, Rotate270
                data.Quality = (int)sldQuality.Value;

                ThreadPool.QueueUserWorkItem(new WaitCallback(Worker), data);
            }
        }

        // läuft in einem Thread des ThreadPools - KEIN direkter Zugriff auf Controls!
        private void Worker(object a)
        {
            ImageData data = a as ImageData;
            try
            {
                JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.FlipHorizontal = data.FlipHorizontal;
                encoder.FlipVertical = data.FlipVertical;
                encoder.QualityLevel = data.Quality;
                encoder.Rotation = data.Rotation;
                encoder.Frames.Add(BitmapFrame.Create(new Uri(data.LoadPath, UriKind.Absolute)));
                FileStream stream = new FileStream(data.SavePath, FileMode.Create);
                encoder.Save(stream);
                stream.Close();
            }
            catch (Exception ex)
            {
                // ein kaputtes Bild soll nicht alles abbrechen
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }

            // Fortschritt melden: Dieser Code läuft im GUI-Thread, also immer nur einer gleichzeitig -> kein lock nötig
            Dispatcher.BeginInvoke(new Action(() =>
            {
                progressBar1.Value++;
                lblStatus.Content = progressBar1.Value + " von " + progressBar1.Maximum + " Bildern";
                if (progressBar1.Value == progressBar1.Maximum)
                {
                    lblStatus.Content = "Fertig! Gespeichert im Unterordner \"converted\"";
                    btnStart.IsEnabled = true;
                }
            }));
        }
    }
}
