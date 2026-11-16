using System;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;

namespace Philosophen
{
    public class Philosopher
    {
        // static = ein Wert für ALLE Philosophen (Zeiten in ms)
        public static int ThinkTime = 1000;
        public static int ThinkVariance = 200;
        public static int EatTime = 200;
        public static int EatVariance = 40;
        public static int ForkTime = 40;

        // Eigenschaft, mit der die Schleife im Thread gestoppt wird
        public bool Running { get; set; }

        private string name;
        private Fork left;
        private Fork right;
        private TextBox textbox;             // Status-TextBox dieses Philosophen
        private Thread thread;
        private Random rnd = new Random();   // jeder Thread hat sein eigenes Random (Random ist nicht thread-sicher)

        public Philosopher(string name, Fork left, Fork right, TextBox textbox)
        {
            this.name = name;
            this.left = left;
            this.right = right;
            this.textbox = textbox;
        }

        public void Start()
        {
            Running = true;
            thread = new Thread(Live);
            thread.IsBackground = true;      // Thread endet mit dem Programm (Fenster zu = alles zu)
            thread.Start();
        }

        public void Stop()
        {
            Running = false;
            thread.Interrupt();              // weckt den Thread aus Sleep/Wait -> ThreadInterruptedException
        }

        // Thread-Methode
        private void Live()
        {
            try
            {
                while (Running)
                {
                    SetStatus(name + " denkt", Brushes.White);
                    Thread.Sleep(RandomTime(ThinkTime, ThinkVariance));

                    SetStatus(name + " wartet auf die linke Gabel", Brushes.Red);
                    left.Take();
                    try
                    {
                        Thread.Sleep(ForkTime);

                        SetStatus(name + " wartet auf die rechte Gabel", Brushes.Red);
                        right.Take();
                        try
                        {
                            Thread.Sleep(ForkTime);

                            SetStatus(name + " isst", Brushes.LightGreen);
                            Thread.Sleep(RandomTime(EatTime, EatVariance));
                        }
                        finally
                        {
                            right.PutBack();   // finally: Gabel wird auch beim Stoppen zurückgelegt
                        }
                    }
                    finally
                    {
                        left.PutBack();
                    }
                }
            }
            catch (ThreadInterruptedException)
            {
                // Stopp-Button: Thread wurde aus Sleep/Wait geweckt -> einfach beenden
            }
            SetStatus(name + " wurde gestoppt", Brushes.LightGray);
        }

        // Durchschnittszeit +/- Varianz, nie negativ
        private int RandomTime(int average, int variance)
        {
            int time = average - variance + rnd.Next(2 * variance + 1);
            if (time < 0)
            {
                time = 0;
            }
            return time;
        }

        // GUI darf nur vom GUI-Thread geändert werden -> über den Dispatcher der TextBox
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
