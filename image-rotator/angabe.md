## Image Rotator

Das Ziel dieser Übung ist es alle Bilder in einem Ordner zu bearbeiten.

Der Ordner kann zuerst fix programmiert werden und später dann mit einem OpenFolderDialog. (https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.openfolderdialog?view=windowsdesktop-8.0) 

Alle Dateien in einem Ordner können mit Hilfe der Directory (https://learn.microsoft.com/en-us/dotnet/api/system.io.directory?view=net-11.0&redirectedfrom=MSDN) Klasse ermittelt werden.

Als Optionen für die Bearbeitung können die Bilder horizontal oder vertikal gespiegelt werden, um 90°, 180° oder 270° gedreht werden und die Jpeg-Qualität zwischen 30 und 100 eingestellt werden. Wählen Sie geeignete GUI-Komponenten für die einzelnen Optionen.

Für das Bearbeiten der Bilder verwenden Sie einen Threadpool.

 

//Dataobjekt data - eigene Klasse
ThreadPool.QueueUserWorkItem(new WaitCallback(Worker), data);
 
...
 
private void Worker(object a)
{
  Dataobjekt data = a as Dataobjekt;
  ...

Der Fortschritt der Bearbeitung soll in einem Fortschrittsbalken visualisiert werden.

progressBar1.Maximum = 100; //Maximalwert des Balkens
progressBar1.Value = 0; //Füllstandswerd des Balkens

Speichern Sie die konvertierten Bilder in einem neuen Ordner.

Bearbeiten von Bildern mit folgendem Code:

JpegBitmapEncoder encoder = new JpegBitmapEncoder();
encoder.FlipHorizontal = false;
encoder.FlipVertical = false;
encoder.QualityLevel = 30;
encoder.Rotation = Rotation.Rotate90;
encoder.Frames.Add(BitmapFrame.Create(new Uri(loadpath, UriKind.Relative)));
FileStream stream = new FileStream(savepath, FileMode.Create);
encoder.Save(stream);
stream.Close();

Testbilder könnt ihr euch z.B. hier (https://archive.org/details/NatureWallpaper1080p) oder hier (https://www.thundercloud.net/infoave/new/over-200-beautiful-photos-for-your-desktop-wallpaper/) herunterladen. Wenn ihr eigene Bilder zum Testen nehmen wollt, macht vorher eine Kopie der Bilder und arbeitet mit der Kopie.
