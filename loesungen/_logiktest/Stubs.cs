// Attrappen für die WPF-Klassen, die die Lösungen benutzen. Damit läuft die Thread-Logik
// der Lösungen als Konsolenprogramm (auch unter Linux) und kann automatisch geprüft werden.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace System.Windows.Threading
{
    // wie der echte Dispatcher: EIN Thread arbeitet alle Aufträge der Reihe nach ab
    public class Dispatcher
    {
        public static readonly Dispatcher Instance = new Dispatcher();
        private BlockingCollection<Delegate> queue = new BlockingCollection<Delegate>();

        private Dispatcher()
        {
            Thread t = new Thread(() => { foreach (Delegate d in queue.GetConsumingEnumerable()) d.DynamicInvoke(); });
            t.IsBackground = true;
            t.Start();
        }

        public void BeginInvoke(Delegate d) { queue.Add(d); }

        // wartet, bis alles abgearbeitet ist, was bis jetzt eingereiht wurde
        public void Flush()
        {
            ManualResetEventSlim done = new ManualResetEventSlim();
            queue.Add(new Action(() => done.Set()));
            done.Wait();
        }
    }
}

namespace System.Windows.Media
{
    public class Brush { }
    public static class Brushes
    {
        public static Brush White = new Brush(), Red = new Brush(), LightGreen = new Brush(), LightGray = new Brush();
    }
}

namespace System.Windows.Controls
{
    using System.Windows.Media;
    using System.Windows.Threading;

    public class Control
    {
        public Dispatcher Dispatcher = Dispatcher.Instance;
        public Brush Background;
        public Action Changed;      // nur für den Test
    }

    public class TextBox : Control
    {
        private string text = "";
        public string Text { get { return text; } set { text = value; Changed?.Invoke(); } }
    }

    public class Label : Control
    {
        public object Content;
    }

    public class ListBoxItem : Control
    {
        public object Content;
    }

    public class ItemCollection
    {
        public List<object> List = new List<object>();
        public Action Changed;      // nur für den Test
        public object CurrentItem;
        public int Count { get { return List.Count; } }
        public void Add(object o) { List.Add(o); Changed?.Invoke(); }
        public void Remove(object o) { List.Remove(o); Changed?.Invoke(); }
        public void MoveCurrentToLast() { CurrentItem = List[List.Count - 1]; }
    }

    public class ListBox : Control
    {
        public ItemCollection Items = new ItemCollection();
        public void ScrollIntoView(object o) { }
    }
}
