using System;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;

namespace DreiRaucher
{
    public class Smoker
    {
        // für alle Raucher gleich (Zeiten in ms)
        public static int SmokeTime = 1000;
        public static int SmokeVariance = 200;

        public bool Running { get; set; }

        private Ingredient own;              // davon hat er unendlich viel
        private Table table;
        private TextBox textbox;
        private Thread thread;
        private Random rnd = new Random();
        private int cigarettes = 0;

        public Smoker(Ingredient own, Table table, TextBox textbox)
        {
            this.own = own;
            this.table = table;
            this.textbox = textbox;
        }

        public void Start()
        {
            Running = true;
            thread = new Thread(Smoke);
            thread.IsBackground = true;
            thread.Start();
        }

        public void Stop()
        {
            Running = false;
            thread.Interrupt();
        }

        private void Smoke()
        {
            try
            {
                while (Running)
                {
                    SetStatus("wartet auf Zutaten (" + cigarettes + " geraucht)", Brushes.Red);
                    table.Take(own);

                    cigarettes++;
                    SetStatus("raucht Zigarette Nr. " + cigarettes, Brushes.LightGreen);
                    int time = SmokeTime - SmokeVariance + rnd.Next(2 * SmokeVariance + 1);
                    if (time < 0)
                    {
                        time = 0;
                    }
                    Thread.Sleep(time);
                }
            }
            catch (ThreadInterruptedException)
            {
                // Stopp gedrückt
            }
            SetStatus("gestoppt (" + cigarettes + " geraucht)", Brushes.LightGray);
        }

        private void SetStatus(string text, Brush color)
        {
            textbox.Dispatcher.BeginInvoke(new Action(() =>
            {
                textbox.Text = text;
                textbox.Background = color;
            }));
        }
    }
}
