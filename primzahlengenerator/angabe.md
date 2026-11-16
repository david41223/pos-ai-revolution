## Primzahlengenerator

Das Programm soll eine frei wählbare Primzahl mit dem Threadpool berechnen.

Erstellen Sie eine WPF Oberfläche auf der der Benutzer die Primzahl auswählen kann die Berechnet werden soll. (z.B. die 465te Primzahl soll Berechnet werden)

Die Berechnung der Primzahl soll in einem Thread erfolgen der über den ThreadPool gestartet wird. Die Berechnung selbst kann vom Beispiel Primzahlberechnung übernommen werden.

Während die Primzahl berechnet wird soll eine Warte-Animation angezeigt werden (Bild (https://www.flaticon.com/free-icons/loading) frei wählbar).

Eine erstes Bild für die Animation soll beim Programm inkludiert sein. Weitere Bilder soll der Benutzer über eine URL angeben können. Laden Sie die URL mit der Funktion DownloadFile des WebClient (https://learn.microsoft.com/en-us/dotnet/api/system.net.webclient?view=net-10.0) (veraltet, aber einfacher als die aktuelle Umsetzung) herunter wenn es ein Bild ist.

Der Benutzer soll dann aus allen verfügbaren Bildern das Bild für die Warteanimation in einer ComboBox auswählen können. 

Animation in WPF erfolgen über sogenannte Storyboards:

<Image Name="image1" Stretch="Fill" Width="124" Height="124" Source="loading_big.png" RenderTransformOrigin="0.5, 0.5">
    <Image.RenderTransform>
        <RotateTransform Name="rotate" Angle="0" />
    </Image.RenderTransform>
</Image>
 
<Window.Resources>
    <Storyboard x:Key="loadingRotation">
        <DoubleAnimation Storyboard.TargetName="rotate" Storyboard.TargetProperty="Angle" From="0" To="360" Duration="0:0:2.0" RepeatBehavior="Forever" />
    </Storyboard>
</Window.Resources>

Das Storybord wird im Window als Resource gespeichert und enthält Animationen (http://msdn.microsoft.com/en-us/library/system.windows.media.animation.aspx). Über den TargetName und das TargetProperty werden diese mit der Transformation (http://msdn.microsoft.com/de-de/library/system.windows.media.transform.aspx) die animiert werden soll verbunden.

Im Code kann das Storyboard dann angezeigt / verborgen und gestartet / gestoppt werden.

using System.Windows.Media.Animation;
 
...
 
Storyboard r = (Storyboard)FindResource("loadingRotation");
r.Begin(this, true);
 
...
 
r.Stop(this);

### Erweiterung

Fügen Sie noch eine ListBox hinzu in der die Primzahlen angezeigt werden. Jedes Mal, wenn eine Primzahl fertig berechnet wird, soll das Ergebnis zur ListBox hinzugefügt werden. Dazu soll noch die Berechnung mehrfach gleichzeitig gestartet werden können. Die Animation soll enden, wenn alle Zahlen erfolgreich berechnet wurden. Jede Zahl soll aber, gleich sobald sie berechnet wurde, zur ListBox hinzugefügt werden.

