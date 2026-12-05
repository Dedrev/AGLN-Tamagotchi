Projekt: Digitales Haustier (Tamagotchi)

Entwurf zur Besprechung – Vorschläge und eigene Ideen aus der Klasse sind ausdrücklich erwünscht.
Ausgangssituation

Ein Spieleentwickler plant ein kleines Konsolenspiel, in dem man ein virtuelles Haustier versorgt. Sie entwickeln in Gruppen (höchstens drei Personen) eine objektorientierte Umsetzung. Der Auftraggeber legt Wert auf eine saubere Klassenstruktur, die sich später leicht erweitern lässt.
Rahmen

    Die Programmiersprache dürfen Sie frei wählen. Die Anforderungen sind bewusst als Konzepte formuliert.
    Eine Konsolenanwendung genügt. Eine grafische Oberfläche ist freiwillig und bringt keinen Vorteil gegenüber einer guten Logik.
    Die Bearbeitung erfolgt teils im Unterricht, teils zu Hause.

Pflichtteil (Basis)

    Eine Basisklasse Haustier mit den Werten Hunger, Laune und Energie (jeweils 0 bis 100). Die Werte sind gekapselt: Sie lassen sich nur über Methoden verändern und bleiben immer im gültigen Bereich.
    Mindestens zwei Tierarten als Unterklassen mit unterschiedlichem Verhalten (z. B. unterschiedlicher Hunger oder andere Reaktion auf Spielen).
    Die Aktionen füttern, spielen und schlafen.
    Ein Zeitschritt pro Runde: Hunger steigt, Energie und Laune verändern sich.
    Ein Konsolenmenü, über das man das Haustier versorgt und seinen Zustand sieht.
    Zustände mit Konsequenzen (z. B. hungrig, müde, krank, tot): Der Zustand bestimmt, welche Aktionen erlaubt sind.
    Futter und Spielzeug als eigene Klassen mit einem Inventar (Komposition). Beide nutzen eine gemeinsame Schnittstelle, z. B. Benutzbar.
    Speichern und Laden: Der Zustand des Haustiers (und des Inventars) wird in eine Datei gesichert (z. B. als JSON) und beim nächsten Start wieder geladen.

Erweiterungen (freiwillig)

Die Liste ist nur eine Anregung. Eigene Ideen sind erlaubt und werden nach ihrem Aufwand im Vergleich zu dieser Liste eingeordnet.

    Klein: weitere Tierarten, Zufallsereignisse, Altersentwicklung
    Mittel: echte Zeitlogik auch bei geschlossenem Programm, Unit-Tests, mehrere Tiere gleichzeitig
    Groß: Datenbank (z. B. SQLite mit Ereignisprotokoll), kleine REST-API, grafische Oberfläche
    Sehr groß: Kämpfe zwischen Haustieren, optional gruppenübergreifend mit Datenübertragung (z. B. über eine REST-Schnittstelle). Hier legen die Gruppen das gemeinsame Datenformat vorher schriftlich fest. Jede Gruppe wird nur für den eigenen Teil bewertet.

Abgabe

    Der Quellcode der Gruppe.
    Eine Dokumentation von höchstens einer A4-Seite: Wie startet man das Programm? Wofür ist jede Klasse zuständig (je ein Satz)? Welche Erweiterungen wurden umgesetzt? Wer hat im Team was gemacht? Ein UML-Diagramm ist nicht nötig.

Bewertung (Entwurf)

    Fachgespräch (70 %): Jede Person erklärt im Einzelgespräch (ca. 7 Minuten) ihren Teil des Programms und beantwortet Fragen zum Code, auch zu kleinen Änderungen.
    Basisimplementierung (15 %)
    Dokumentation (15 %)
    Erweiterungen sind Bonus. Sie zählen nur, wenn Sie sie im Fachgespräch erklären können.
