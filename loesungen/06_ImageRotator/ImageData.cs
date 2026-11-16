using System.Windows.Media.Imaging;

namespace ImageRotator
{
    // Das "Dataobjekt" aus der Angabe: alles, was EIN Worker für EIN Bild braucht.
    // Der Worker darf nicht auf die GUI zugreifen -> der Button-Handler liest die Werte aus und packt sie hier hinein.
    public class ImageData
    {
        public string LoadPath { get; set; }
        public string SavePath { get; set; }
        public bool FlipHorizontal { get; set; }
        public bool FlipVertical { get; set; }
        public Rotation Rotation { get; set; }
        public int Quality { get; set; }
    }
}
