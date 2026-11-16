## Multithreaded Counter

Erstellen Sie ein neues Windows-Konsolenprojekt.

Erstellen Sie eine Klasse in der mehrere Threads (min. 3) gemeinsam einen Counter hochzählen. Jeder Thread soll eine aufsteigende ID haben (beginnend mit 2) und jedes mal nachdem der Thread den Counter erhöht soll folgender Code ausgeführt werden:

if (counter % id == 0)
{
  Console.WriteLine("ID: {0,3} Counter: {1,8} Modulo: {2}", id, counter, counter % id);
}

Die Anzahl der Threads und wie oft jeder Thread den Counter erhöht soll in den Befehlszeilenargumenten einstellbar sein. Starten Sie möglichst alle Threads gleichzeitig.

Starten Sie das Programm mehrmals und analysieren sie die Ausgabe.
