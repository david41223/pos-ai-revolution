## Drei Raucher

### Problem-Beschreibung

Ein Tabakwarenhändler und drei Raucher sitzen zusammen an einem Tisch. Zum Rauchen benötigen die Raucher folgende Dinge: Tabak, Zigarettenpapier und Streichhölzer. Jeder der Kettenraucher hat einen unendlichen Vorrat an genau einer Ressource: Raucher A hat unendlich viel Tabak, Raucher B unendlich viel Zigarettenpapier und Raucher C unendlich viele Streichhölzer. Der Tabakwarenhändler hat von allen drei Zutaten unendlich viel Vorrat.

Ist der Tisch leer, wählt der Tabakwarenhändler zwei der drei Zutaten zufällig aus und legt sie auf den Tisch. Einer der Raucher kann nun mit seiner passenden dritten Zutat eine Zigarette drehen und rauchen. Da die Raucher immer rauchen wollen, nimmt der entsprechende Raucher die Zutaten auf und beginnt zu rauchen. Der Verkäufer kann nun wieder zufällig Zutaten auf den Tisch legen. Der gerade belieferte Raucher könnte für ihn passende Zutaten aber erst dann vom Tisch nehmen, wenn er seine Zigarette zu Ende geraucht hat. Sind die zufälligen Zutaten für einen anderen Raucher geeignet, so kann dieser sie vom Tisch nehmen und rauchen. Der Tabakwarenhändler legt immer neues Material auf den Tisch, wenn er leer ist, und muss andernfalls warten. 

### Aufgabe

Entwickeln Sie eine geeignet GUI für dieses Problem. Die Zeit die jeder Raucher für die Zigarette braucht soll ähnlich wie bei den Philosophen einstellbar sein. Zusätzlich soll auf jeden Fall immer der Zustand der einzelnen Raucher dargestellt werden.

Überlegen Sie wie das Problem lösbar ist. Planen Sie die Resourcen und Prozesse bevor Sie mit der Umsetzung beginnen. Achten Sie darauf, dass nie zwei Raucher die gleiche Zutat nehmen. 

### Hinweise

Für Papier, Tabak und die Streichhölzer kann ein Enum verwendet werden.

Auf den Tisch darf nie mehr als eine Person (egal ob Raucher oder Händler) zugreifen. Verwenden Sie Wait / Pulse wenn eine Person nicht handeln kann. 

### Erweiterung

Implementieren Sie eine Möglichkeit den Deadlock in dem Beispiel zu Vermeiden / zu Verhindern oder zu Erkennen und zu Beheben. Dokumentieren Sie die Änderungen im Code die dafür notwendig sind und welche der drei Möglichkeiten Sie implementieren. Die Raucher-Leistung (Zigaretten pro Zeit) soll sich durch die Änderungen so wenig wie möglich verringern.
