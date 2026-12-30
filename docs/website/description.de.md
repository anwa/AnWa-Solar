## Passt der String zum Wechselrichter?

Wie viele Module darfst du in Reihe schalten, und hält der Wechselrichter die Spannung auch an einem eiskalten Morgen aus? AnWa-Solar prüft die Strings jedes MPPT-Eingangs gegen die Grenzen des Wechselrichters: Spannung, Strom, Leistung und MPPT-Bereich, über den ganzen Temperaturbereich der Zellen. Das Ergebnis siehst du sofort, wenn du einen Regler bewegst. Dazu kommen Netzanschluss, Kabel, Sicherungen, Batterie und ein Bericht zum Weitergeben.

## Was das Programm kann

**Strings auslegen**

- **Stringberechnung:** Für jeden MPPT wählst du Modul, Module pro String und parallele Strings. Ein Balken zeigt das Spannungsfenster, eine Tabelle jeden Wert mit seiner Grenze.
- **Erlaubte Modulzahl und Hinweise:** Der zulässige Bereich ist am Regler markiert. Ist eine Grenze verletzt, steht dabei, um wie viel und was zu ändern ist.
- **Temperatur und Sicherheitsabschlag:** Du legst die tiefste und höchste Zelltemperatur fest. Der Abschlag verschärft jede Grenze des Wechselrichters.
- **MPPT ausschalten:** Ein Eingang lässt sich aus der Rechnung nehmen, ohne dass seine Werte verloren gehen.

**Netz, Kabel und Batterie**

- **AC-Seite und Netzanschluss:** DC/AC-Verhältnis, Schieflast, vereinfachte Anmeldung und Einspeisebegrenzung, mit Grenzen, die du anpassen kannst.
- **Kabel:** Strangkabel, AC-Leitung und Batteriekabel mit Querschnitt, Strombelastbarkeit und Spannungsfall. Den Querschnitt bestimmt das Programm, oder du gibst ihn vor und lässt ihn prüfen. Die Anschlusskabel der Module sind eingerechnet.
- **Sicherungen:** Strangsicherungen, wenn sie nötig sind, Leitungsschutzschalter und Batteriesicherungen.
- **Batteriespeicher:** Prüft die Batteriebank gegen den Batterieeingang eines Hybrid-Wechselrichters: Spannung, Anzahl der Module, Ströme und Energie, mit oder ohne Sammelschiene.

**Projekte und Bericht**

- **Projekte:** Jede Auslegung ist ein eigenes Projekt mit Kunde, Adresse und Notiz. Änderungen werden automatisch gespeichert.
- **Bericht:** Alle Werte, Regeln und Formeln zum Nachrechnen, als PDF, HTML oder Markdown.
- **Export als ZIP:** Bericht, vorhandene Datenblätter und Projektdatei in einem Paket.

**Module, Wechselrichter und Batterien**

- **Mitgelieferte Komponenten:** Module von AIKO, Ja-Solar und Trina, Wechselrichter von Deye, Batterien von Deye und Felicity.
- **Datenblatt-Import:** Liest die Werte einer ganzen Serie aus dem PDF des Herstellers. Du siehst, welche Werte gefunden wurden, und prüfst jeden, bevor du ihn übernimmst.
- **Komponentendatenbank:** Serien ansehen, anlegen, ändern und ausblenden. Zu jeder Serie passt ein deutsches und ein englisches Datenblatt.

**Außerdem**

- **Einstellungen:** Ordner für Projekte und Exporte und die Vorgaben, mit denen neue Projekte beginnen.
- **Deutsch und Englisch**, helles und dunkles Design, Handbuch im Programm mit F1.

## Erste Schritte

1. Lade das Setup herunter und starte es. Du brauchst Windows 11 (x64); .NET ist enthalten. Das Setup ist nicht signiert, deshalb warnt Windows vor einem unbekannten Herausgeber. Vergleiche die Prüfsumme auf dieser Seite.
2. Lege beim Start ein neues Projekt an und wähle den Wechselrichter.
3. Wähle für jeden MPPT ein Modul und stelle die Anzahl mit den Reglern ein. Fehlt dein Modul, importiere sein Datenblatt.

Der Bericht und das Handbuch werden mit der Microsoft Edge WebView2 Runtime angezeigt, die zu Windows 11 gehört. Eine neuere Version ersetzt die installierte und behält deine Projekte und Einstellungen.

## Daten und Netzwerk

- Projekte, Einstellungen, eigene Komponenten und Logdateien liegen in `%LOCALAPPDATA%\AnWa-Solar` auf deinem Computer. Für die Projekte kannst du einen anderen Ordner wählen.
- Beim Deinstallieren bleibt dieser Ordner erhalten. Lösche ihn selbst, wenn du ihn nicht mehr brauchst.
- AnWa-Solar hat keine Online-Funktion und braucht keine Internetverbindung. Auch der Datenblatt-Import läuft auf deinem Computer. Links öffnet dein Browser.

## Grenzen

- Das Ergebnis ist eine Planungshilfe und ersetzt keine Elektrofachkraft.
- Das Programm berechnet weder Ertrag noch Wirtschaftlichkeit, und es wählt die Batterie nicht nach deinem Verbrauch aus.
- Ob Hersteller Wechselrichter und Batterie füreinander freigegeben haben, prüft es nicht.
- Die Grenzen für den Netzanschluss hängen von deinem Netzbetreiber ab. Prüfe die Vorgaben, bevor du dich darauf verlässt.
- Der Datenblatt-Import kann Werte übersehen oder falsch lesen. Gescannte Datenblätter enthalten keinen Text, ihre Werte trägst du von Hand ein.
