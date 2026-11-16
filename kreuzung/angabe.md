## Kreuzung

### Aufgabe

Es soll eine Kreuzung und mehrere Autos simuliert werden. Erstellen Sie ein WPF-Projekt mit den Klassen Car (Auto) und Crossroad (Kreuzung) zusätzlich zum MainWindow.

Erzeugen Sie mit einem Start-Button x neue Autos, wobei die Anzahl x in der GUI eingegeben werden kann. Jedes Auto soll ein eigener Thread sein (drive Methode), eine fortlaufende ID (id) bekommen, sowie eine zufällige Richtung (direction) aus der die Kreuzung angefahren wird (Nord, Süd, Ost, West).

Die Autos werden in der GUI in ListBoxen dargestellt. (Je eine für Osten, Westen, Süden und Norden und eine für die Kreuzung selbst). Die Autos sollen eine ToString-Methode haben in der die Information des Autos ausgegeben werden (ID, Richtung, Status mittels Farbe, ...)

Die Autos sollen nach einer zufälligen Zeit (zwischen 1000 und 10000 ms) die Kreuzung erreichen. Die Fahrt über die Kreuzung (cross Funktion der Kreuzung) dauert für alle Autos gleich lange (1000 ms). Achten Sie, dass alle Autos über die selbe Kreuzung fahren.

Die Art der Kreuzung soll über eine ComboBox auswählbar sein.

### Kleine Kreuzung (Basisversion, Klasse Crossroad)

Diese Kreuzung hat leider nur Platz für ein Auto (zwei einspurige Straßen), es kann also immer nur ein Auto gleichzeitig die Kreuzung überqueren. Stellen Sie sicher, dass nie zwei Autos in der Kreuzung kollidieren. (auch keine Autos aus der gleichen Richtung)

### Mehrere Spuren

Erstellen Sie eine Klasse LargeCrossroad die von Crossroad erbt (https://learn.microsoft.com/de-de/dotnet/csharp/fundamentals/tutorials/inheritance). Die LargeCrossroad überschreibt die cross Funktion der Crossroad und ist an sich identisch vom Verhalten mit der Crossroad-Klasse. Die LargeCrossroad hat jedoch mehrere Spuren wodurch mehrere Autos gleichzeitig aus Nord und Süd oder aus Ost und West die Kreuzung queren können. Es sollten jedoch nie Autos gleichzeitig aus sich kreuzenden Richtungen fahren. Hinweis: Die cross Funktion muss in der Crossroad-Klasse als virtual und in der LargeCrossroad als override gekennzeichnet werden (einfach vor die Funktion schreiben).

### Ampel

Erstellen Sie eine Klasse AmpelCrossroad die von Crossroad erbt. Die AmpelCrossroad hat eine Ampel (eigener Thread) der dafür sorgt, dass die Kreuzung nicht falsch überfahren wird. Die Ampel soll 3 Sekunden lang den Verkehr aus Süd und Nord freigeben, dann 2 Sekunden warten (damit alle Autos die Kreuzung verlassen können) , dann den Verkehr von Ost und West freigeben, dann wieder 2 Sekunden Wartezeit worauf der Durchlauf von neuem beginnt. Es sollen Signale verwendet werden damit die Autos die Kreuzung nicht falsch durchfahren.

Geben Sie den Status der Ampel ebenfalls auf der GUI aus.

### Sensor-Ampel

Erstellen Sie eine weitere Klasse SensorAmpelCrossroad-Klasse die ebenfalls von Crossroad erbt. Die SensorAmpelCrossroad-Klasse soll identisch zur AmpelCrossroad-Klasse sein mit dem einzigen Unterschied, dass die SensorAmpelCrossroad standardmäßig immer den Verkehr von Nord-Süd Richtung durchlässt (min. 3 Sekunden lang). Wenn ein Autos aus Ost oder West kommt wird die Nord-Süd Richtung gestoppt und nach 2 Sekunden Wartezeit die Ost-West Richtung für 3 Sekunden frei gegeben. Danach wird nach einer weiteren Wartezeit von 2 Sekunden wieder die Nord-Süd-Richtung für mindestens 3 Sekunden freigegeben bzw. so lange bis wieder ein Auto aus Ost oder West den Sensor auslöst.

### Erweiterung

Erstellen Sie weitere Kreuzungsversionen oder spezielle Autofahrer. Z.B. eine Kreuzung mit Vorrang, ... oder Autofahrer die Abbiegen, ...
