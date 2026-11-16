## Floodfill

https://de.wikipedia.org/wiki/Floodfill

Flutfüllung bzw. Floodfill ist ein Begriff aus der Computergrafik. Es ist ein einfacher Algorithmus, um Flächen zusammenhängender Pixel einer Farbe in einem digitalen Bild zu erfassen und mit einer neuen Farbe zu füllen.

Ausgehend von einem Pixel innerhalb der Fläche werden jeweils dessen Nachbarpixel darauf getestet, ob diese Nachbarpixel auch die alte Farbe enthalten. Jedes gefundene Pixel mit der alten Farbe wird dabei sofort durch die neue Farbe ersetzt.

Zwei Varianten des Algorithmus sind gängig:

    Es werden jeweils die vier benachbarten Pixel oben, unten, links und rechts vom Ausgangspunkt untersucht.
    Es werden jeweils die acht benachbarten Pixel oben, unten, links, rechts, oben-links, oben-rechts, unten-links und unten-rechts vom Ausgangspunkt untersucht.

https://www.eduvidual.at/pluginfile.php/9826999/mod_page/content/2/Bildkoordinaten.png
https://www.eduvidual.at/pluginfile.php/9826999/mod_page/content/2/Recursive_Flood_Fill_4_%28aka%29.gif

### Aufgabe
In der Angabe Floodfill Projekt (im selben Ordner) ist bereits ein Projekt vorbereitet mit einem Konturenbild. In der LeftMouseButtonDown-Funktion soll nun ein neuer Thread gestartet werden, der die gewählte Fläche mit dem Floodfill-Algorithmus einfärbt.
