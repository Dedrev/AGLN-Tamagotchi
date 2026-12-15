# AGLN Tamagotchi

> Ein virtuelles Haustier (Tamagotchi), um das man sich über die Zeit hinweg kümmern muss – inklusive Pflege, Status-Effekten, Items und Kämpfen.

## 1. Programm starten

### Voraussetzungen
* **.NET SDK** (aktuelles SDK passend zur Projektdatei)

### Ausführung
1. Repository klonen und in das Projektverzeichnis wechseln:
   ```bash
   git clone [Repository-URL]
   cd [Projektordner]
   ```
2. Anwendung starten (benötigte Pakete werden automatisch geladen und die Datenbank eingerichtet):
   ```bash
   dotnet run
   ```

## 2. Klassenübersicht
Das ist nur eine uebersicht bei der nur die wichtigsten sachen genannt werden.

| Klasse | Zuständigkeit |
| :--- | :--- |
| **`Program`** | Steuert den Programmstart, initialisiert die Komponenten und verwaltet die Hauptschleife des Spiels. |
| **`[Router]`** | *[Zusteandig fuer das Navigieren und Rendern der WindowViews]* |
| **`[WindowView]`** | *[Representation einer View mit angepasten Eigenschaften um mit dem Renderer wie auch Router zu interagieren]* |
| **`[Player]`** | *[Representation des Spielstandes mit noetigen informationen wie welche items oder welches Tamagotchi]* |
| **`[Tamagotchi]`** | *[Das worum es geht ein Tamagotchi mit States wie auch die verschiedenen aktionen die man mit dem unternehmen kann.]* |
| **`[TypeChart]`** | *[Gibt multipliere zurueck mit wie stark die attacke gegen den defender ist]* |
| **`[TamagotchiView]`** | *[Hauptansicht bei der man mit dem Tamagotchi interagieren kann]* |
| **`[BattleView]`** | *[Kampfansicht bei der Kampfaktionen ausgefuehrt werden koennen]* |
| **`[View.Components]`** | *[Namespace fuer UI components.(Zusammengefasst)]* |

## 3. Umgesetzte Erweiterungen

* **Persistenter Speicherstand (ORM & Datenbank):** Spielstände und Fortschritte werden über ein ORM-Framework dauerhaft in einer Datenbank gespeichert.
* **Dynamisches Stat- & Reaktionssystem:** Jede Aktion (wie Schlafen, Spielen oder Füttern) löst eine direkte Reaktion aus und verändert die Statuswerte des Haustiers.
* **Status-Effekte & Item-System:** Das Haustier kann von verschiedenen Status-Effekten betroffen sein und gezielt mit Items versorgt werden.
* **ASCII-Art Darstellung:** Visuelle Darstellung des Tamagotchis und seiner Zustände direkt in der Konsole.
* **Kampfsystem (Pokémon-inspiriert):** Rundenbasierte Kämpfe für das Tamagotchi *(in Umsetzung / Erweiterung)*.
* **Gegensteande:** Inventar System mit gegensteande Nutzung mit Dynamischen Effekten*.

## 4. Aufgabenverteilung im Team

| Teammitglied | Übernommene Aufgaben |
| :--- | :--- |
| **[Dein Name]** | Gemeinsame Projektplanung, Architektur, Implementierung der Spiellogik, Datenbankanbindung und Erweiterungen. |
| **[Name Partner]** | Gemeinsame Projektplanung, Implementierung der Kernfunktionen, UI/Konsolenausgabe und Testing. |
