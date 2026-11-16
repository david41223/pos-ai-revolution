using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Controls;

namespace DreiRaucher
{
    public enum Ingredient { Tabak, Papier, Streichhoelzer }

    // Der Tisch ist die gemeinsame Ressource: Es darf immer nur EINE Person zugreifen (lock).
    // Wer gerade nicht handeln kann, wartet mit Monitor.Wait und wird mit PulseAll geweckt.
    //
    // ERWEITERUNG - gewählte Möglichkeit: Deadlock VERHINDERN
    //  1) Ein Raucher nimmt die zwei Zutaten in EINEM Schritt (Take). Er hält nie eine Zutat
    //     und wartet auf die zweite -> zwei Raucher können sich nicht gegenseitig blockieren.
    //  2) PulseAll statt Pulse: Pulse weckt nur EINEN beliebigen Wartenden. Ist das der falsche
    //     Raucher, legt er sich wieder schlafen und niemand weckt den richtigen -> alle warten für immer.
    //  Leistung: Es wird nie unnötig gewartet, nur ein paar Threads wachen kurz umsonst auf.
    public class Table
    {
        private List<Ingredient> items = new List<Ingredient>();   // leer = Tisch ist leer
        private object lockObj = new object();
        private TextBox textbox;

        public Table(TextBox textbox)
        {
            this.textbox = textbox;
        }

        // Händler: legt zwei Zutaten hin, sobald der Tisch leer ist
        public void Put(Ingredient a, Ingredient b)
        {
            lock (lockObj)
            {
                while (items.Count > 0)
                {
                    Monitor.Wait(lockObj);
                }
                items.Add(a);
                items.Add(b);
                Show(a + " + " + b);
                Monitor.PulseAll(lockObj);      // alle Raucher wecken, der passende nimmt
            }
        }

        // Raucher: wartet, bis genau die zwei Zutaten liegen, die ihm fehlen, und nimmt beide
        public void Take(Ingredient own)
        {
            lock (lockObj)
            {
                // Tisch leer ODER meine eigene Zutat liegt dort -> nicht für mich
                while (items.Count == 0 || items.Contains(own))
                {
                    Monitor.Wait(lockObj);
                }
                items.Clear();
                Show("leer");
                Monitor.PulseAll(lockObj);      // Händler wecken
            }
        }

        private void Show(string text)
        {
            textbox.Dispatcher.BeginInvoke(new Action(() =>
            {
                textbox.Text = text;
            }));
        }
    }
}
