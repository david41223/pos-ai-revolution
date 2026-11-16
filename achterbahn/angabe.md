## Achterbahn

Angenommen, es gibt n Passagiere und eine Achterbahn mit einem Wagen mit Platz für x Passagiere. (x < n)

Die Passagiere stellen sich immer wieder bei der Achterbahn an. Der Wagen der Achterbahn fährt allerdings nur los, wenn er voll besetzt ist. Nach Abschluss einer Fahrt wandert jeder Passagier rund um den Vergnügungspark vor der Rückkehr zur Achterbahn für eine weitere Fahrt. Aus Gründen der Sicherheit, fährt der Wagen nur t Fahrten und wird dann abgeschaltet.

Die Passagiere und der Wagen sollen durch Threads repräsentiert werden, und folgende Bedingungen müssen erfüllt werden:

    Der Wagen fährt immer mit genau x Passagieren.
    Keine Passagiere springen ab, während der Wagen fährt.
    Keine Passagiere versuchen zu-zusteigen, während der Wagen fährt.
    Keine Passagiere versuchen sich für eine weitere Fahrt anzustellen, während sie auf einer Fahrt mitfahren.

Erstellen Sie eine passende GUI um den Zustand zu visualisieren. Alle bisher durchgenommenen Thread-Techniken können verwendet werden. Überlegen Sie gut wie das Problem gelöst werden kann bevor Sie beginnen. Die folgende Grafik kann als Orientierungshilfe verwendet werden. 

Eine neue Zeile können Sie der Listbox mit folgendem Code hinzufügen:

listBox1.Items.Add("Neuer Text");
listBox1.Items.MoveCurrentToLast();
listBox1.ScrollIntoView(listBox1.Items.CurrentItem);
