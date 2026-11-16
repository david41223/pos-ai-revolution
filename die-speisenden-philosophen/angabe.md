## Die speisenden Philosophen

https://www.eduvidual.at/pluginfile.php/9826998/mod_page/content/10/blobid0.png

Es sitzen fünf Philosophen an einem runden Tisch, und jeder hat einen Teller mit Spaghetti vor sich. Zum Essen von Spaghetti benötigt jeder Philosoph zwei Gabeln. Allerdings waren im Haushalt nur fünf Gabeln vorhanden, die nun zwischen den Tellern liegen. Die Philosophen können also nicht gleichzeitig speisen.

Die Philosophen sitzen am Tisch und denken über philosophische Probleme nach. Wenn einer hungrig wird, greift er zuerst die Gabel links von seinem Teller, dann die auf der rechten Seite und beginnt zu essen. Wenn er satt ist, legt er die Gabeln wieder zurück und beginnt wieder zu denken. Sollte eine Gabel nicht an ihrem Platz liegen, wenn der Philosoph sie aufnehmen möchte, so wartet er, bis die Gabel wieder verfügbar ist.

### Aufgabe

Erstellen Sie eine neue Windows-WPF-Anwendung. Erstellen Sie Steuerelemente für folgende Punkte:

    Die Namen der 5 Philosophen (frei wählbar)
    Den Status jedes Philosophen (Label oder TextBox)
    Die Durchschnittszeit die alle Philosophen denken (default 1000)
    Die Varianz der Denkzeit (default 200)
    Die Durchschnittszeit die alle Philosophen essen(default 200)
    Die Varianz der Esszeit (default 40)
    Die Zeit die die Philosophen zum Aufnehmen der Gabel brauchen (default 40)
    Ein Label das angibt das alle Zeiten in ms sind
    Einen Start- und einen Stopp-Button

Die Zeit die jeder Philosoph denkt / isst ist wie folgt definiert: Durchschnittszeit +/- Varianz. Achten Sie darauf, dass die Zeit nicht negativ wird.

Planen und erstellen Sie eine Klasse Philosopher und eine Klasse Fork.

Stellen Sie sicher, dass keine zwei Philosophen die gleiche Gabel nehmen.

Zur besseren Veranschaulichung soll die Textbox mit der Statusmeldung farbig untermalt werden. Und zwar weiß beim Denken, grün beim Essen und Rot beim Warten.

Um die Zeiten für das Denken / Essen / Aufnehmen der Gabel abzuwarten verwenden Sie die Thread.Sleep(int ms) Methode.

Wenn der Stopp-Button gedrückt wird sollen die Philosophen alle Aktionen abbrechen. Da die Thread.Abort() Methode im .Net Core Framework nicht mehr unterstützt wird, fügt bei den Philosophen eine bool Eigenschaft hinzu mit der die Schleife im Thread stoppt. Ruft dann bei allen Threads Thread.Interrupt() auf um eventuelle Blockierungen aufzuheben.

### Hinweise


    Wenn die TextBoxen,... in anderen Klassen verwendet werden sollen, muss auf die Namespaces geachtet werden.

Namespaces:

using System.Windows.Controls;
using System.Windows.Media;

    Ändern der Steuerelemente aus einem anderen Thread:

 

//Ausführlicher Code mit allen Optionen

try
{
  textbox.Dispatcher.BeginInvoke(
    System.Windows.Threading.DispatcherPriority.Normal
    , new System.Windows.Threading.DispatcherOperationCallback(delegate
    {
      //eigentliche Änderungen
      textbox.Text = "denkt";
      textbox.Background = Brushes.White;
      textbox.UpdateLayout();
      //--
      return null;
    }), null);
}
catch (Exception ex)
{
  System.Diagnostics.Debug.WriteLine(ex.ToString());
}

//Kurzvariante mit Lambda-Funktion
textbox.Dispatcher.Invoke(new Action(() =>
{
    textbox.Text = "denkt";
    textbox.Background = Brushes.White;
}));

> Verwendung von Random (http://msdn.microsoft.com/en-us/library/system.random.aspx) in C#.
> Bilder (https://www.wpf-tutorial.com/de/493/grundlegende-kontrollobjekte/das-image-kontrollobjekt/) in WPF anzeigen 
