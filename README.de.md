# AnWa-Solar

[English](README.md) | **Deutsch**

AnWa-Solar ist ein Windows-Programm zum Auslegen von PV-Strings. Es prüft die Strings jedes MPPT-Eingangs eines Wechselrichters über einen Zelltemperaturbereich gegen die Grenzen des Wechselrichters (Spannung, Strom, Leistung, MPPT-Bereich) und erstellt einen Markdown-Bericht. Jede Auslegung wird automatisch als Projekt gespeichert.

Es prüft außerdem die AC-Seite und den Netzanschluss, bemisst Kabel und Sicherungen und prüft eine Batteriebank gegen den Batterieeingang eines Hybrid-Wechselrichters.

## Funktionen

- **Projekte**: Jede Auslegung ist eine Projektdatei in `%LOCALAPPDATA%\AnWa-Solar\Projects` mit Projektdaten (Name, Kunde, Adresse, Notizen), allen Eingaben und Kopien der Stammdatenwerte. Ein Dialog beim Start öffnet das letzte Projekt (Enter), eines der fünf zuletzt geöffneten oder ein neues; Änderungen werden automatisch gespeichert. **ZIP exportieren** legt den Bericht als PDF, die Datenblätter und die Projektdatei in einem Ordner ab.
- Reiter **Stringberechnung** mit zwei Spalten:
  - **Konfiguration**: der Wechselrichter mit seinen Datenblattwerten, die Parameter (minimale und maximale Zelltemperatur, Tmin standardmäßig −20 °C und Tmax standardmäßig 70 °C, und der Sicherheitsabschlag) und eine Karte je MPPT mit Modulauswahl, Schiebereglern für Module pro String und parallele Strings und einem Schalter, der einen MPPT ausschaltet, ohne dass seine Werte verloren gehen. Der Schieberegler der Module markiert den zulässigen Bereich.
  - **Ergebnisse**: werden bei jeder Änderung neu berechnet. Ein Banner mit dem Gesamtstatus; eine Karte je MPPT mit einer Grafik des Spannungsfensters, einer Tabelle der niedrigsten und höchsten Werte gegen die Grenzen, der zulässigen Modulanzahl und den Hinweisen mit Empfehlungen; die AC-Seite und der Netzanschluss (DC/AC-Verhältnis, Scheinleistung gegen die vereinfachte Anmeldung, Schieflast einphasiger Wechselrichter, AC-Strom, Einspeisegrenze); die Bemessung von Kabeln und Sicherungen (Strangkabel mit den Modulanschlusskabeln, Strangsicherungen nach IEC 62548, AC-Leitung und Leitungsschutzschalter, Batteriekabel mit oder ohne Sammelschiene und ihre Sicherungen, aus den Normtabellen in `Data/CableTables.json`); die Prüfung des Batteriespeichers gegen den Batterieeingang eines Hybrid-Wechselrichters (Bankspannung, Modulanzahlen, Lade- und Entladestrom, Energie); und die Grenzen des Wechselrichters aus dem Datenblatt und mit Sicherheitsabschlag.
- Reiter **Bericht**: Markdown-Bericht der aktuellen Konfiguration mit einer Vorschau (Microsoft Edge WebView2), die die Formeln mit KaTeX darstellt. Das Markdown lässt sich kopieren oder speichern, und der Bericht lässt sich als einzelne HTML-Datei (Formeln dargestellt, Schriften eingebettet, ohne Internet nutzbar) oder als PDF im Format A4 exportieren. Die Vorschau funktioniert ohne Internet; KaTeX wird mit dem Programm ausgeliefert. WebView2 legt seine Daten in `%LOCALAPPDATA%\AnWa-Solar\WebView2` ab. Die Microsoft Edge WebView2 Runtime ist Teil von Windows 11; ohne sie zeigt der Reiter den Markdown-Quelltext.
- Stammdaten von PV-Modulen, Wechselrichtern und Batterien in Seriendateien (eine JSON-Datei je Herstellerserie mit ihren Leistungsklassen); ungültige Einträge werden übersprungen und gemeldet.
- Fenster Komponentendatenbank: ein Baum aus Arten, Herstellern und Serien und ein Editor mit einer Spalte je Leistungsklasse; eigene Serien anlegen, ändern, umbenennen und löschen, Datenblätter anhängen; mitgelieferte Serien werden als eigene Kopien gespeichert.
- Datenblatt-Import: liest ein PDF-Datenblatt einer PV-Modul-, Wechselrichter- oder Batterieserie (PdfPig, ohne Internet), zeigt die erkannten Werte je Leistungsklasse oder Modell zum Prüfen und Ergänzen und speichert sie mit einer Kopie des Datenblatts in den eigenen Stammdaten in `%LOCALAPPDATA%\AnWa-Solar\Data`. Eine Serie behält ein deutsches und ein englisches Datenblatt; angezeigt und exportiert wird das in der Sprache des Programms, sonst das einzige. Gespeicherte Datenblätter öffnen sich aus den Auswahldialogen und dem Hauptfenster in einem Betrachter.
- Deutsch und Englisch: Die Einstellungsseite (Zahnrad-Knopf) legt die Sprache, das Design, die Projekt- und Exportordner und die Standardwerte neuer Projekte fest. Die Sprache gilt nach einem Neustart für Fenster, Ergebnisse, Bericht, Projektexport und Handbuch, mit Zahlen und Datumsangaben in ihrem Format.
- Heller und dunkler Modus: Der Design-Knopf in der Titelleiste wechselt System → Hell → Dunkel; System folgt dem App-Design von Windows. Die Wahl wird gespeichert.
- Benutzerhandbuch (F1 oder der Buch-Knopf) mit Seitenbaum, Suche und Formeln; die Seiten liegen in [docs/manual/de](docs/manual/de) (englisch in [docs/manual](docs/manual)) und sind in das Programm eingebettet.
- Fenster Über mit Version, Build, Laufzeitumgebung, Installations- und Datenordnern, Kontakt (Andreas Wansner, andreas@anwa-soft.de) und Lizenz.
- Eigene Titelleiste und Dialoge im Stil des Programms, im hellen und dunklen Modus.
- Strukturierte Logs im Format JSONL.

## Voraussetzungen zum Bauen

- Windows 11 (x64)
- .NET 11 SDK (Zielframework `net11.0-windows`, SDK in `global.json` festgelegt)
- Visual Studio 2026 oder die `dotnet`-CLI

## Installation

Installiere die MSI `AnWaSolar-Setup-X.Y.Z.msi` (Windows 11, x64). Sie installiert für alle Benutzer nach `C:\Program Files\AnWa-Solar`, legt eine Verknüpfung im Startmenü an und braucht keine eigene .NET-Installation. Eine neuere MSI ersetzt die installierte Version; Einstellungen und Logs in `%LOCALAPPDATA%\AnWa-Solar` bleiben erhalten. Wie die MSI gebaut wird, beschreibt [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md) (englisch).

## Bauen und starten

1. Repository klonen: https://github.com/anwa/AnWa-Solar.git
2. Die Designbibliothek von AnWa-Soft bereitstellen: `nuget.config` nimmt das Paket `AnWaSoft.Design.Wpf` aus dem lokalen Feed `D:\Workspace\Claude\Design\packages`, den `dotnet pack -c Release` im Design-Repository füllt. Ohne diesen Feed schlägt die Wiederherstellung der Pakete fehl.
3. Im Hauptordner des Repositorys bauen und testen:

   ```powershell
   dotnet build -warnaserror
   dotnet test
   ```

4. Das Programm mit `dotnet run --project src/AnWaSolar.App` starten, oder `AnWaSolar.slnx` in Visual Studio öffnen und `AnWaSolar.App` starten.

## Berechnung

Für jeden eingeschalteten MPPT werden die Modulwerte linear auf die Zelltemperatur umgerechnet: x(T) = x(25 °C) · (1 + α · (T − 25 °C)), mit α in %/°C aus dem Datenblatt.

| Prüfung | Wert | Grenze |
|---|---|---|
| Max. DC-Spannung | Module × Voc(Tmin) | max. DC-Eingangsspannung |
| MPPT-Obergrenze | Module × Vmpp(Tmin) | Obergrenze des MPPT-Bereichs |
| MPPT-Untergrenze | Module × Vmpp(Tmax) | Untergrenze des MPPT-Bereichs |
| Startspannung | Module × Vmpp(Tmax) | Startspannung |
| Kurzschlussstrom | Strings × Isc (höherer Wert von Tmin und Tmax) | max. Kurzschlussstrom pro MPPT |
| Eingangsstrom | Strings × Impp (höherer Wert von Tmin und Tmax) | max. Eingangsstrom pro MPPT |
| Strings pro MPPT | parallele Strings | max. Strings pro MPPT |
| DC-Leistung | Module × Strings × Pmax(Tmin) | max. DC-Eingangsleistung / Anzahl der MPPTs |

- Der Sicherheitsabschlag verschärft jede Grenze: Maximalwerte werden um den Abschlag gesenkt, Minimalwerte um ihn angehoben.
- Vmpp verwendet den Vmpp-Temperaturkoeffizienten des Moduls. Die meisten Datenblätter nennen ihn nicht; dann dient der Pmax-Koeffizient als konservative Näherung. Impp wird als Pmax / Vmpp berechnet.
- Beispiel: Voc = 45,02 V, α(Voc) = −0,22 %/°C, Tmin = −20 °C ergibt Voc(Tmin) = 45,02 V · (1 + 0,22 % · 45) = 49,48 V pro Modul.

## Stammdaten

Die Dateien in `src/AnWaSolar.Core/Data/` werden in den Ordner `Data` neben der Programmdatei kopiert und sind zur Laufzeit schreibgeschützt. Module, Wechselrichter und Batterien sind in Serien geordnet: eine JSON-Datei je Serie in `Data/Modules`, `Data/Inverters` und `Data/Batteries`, darunter ein Ordner je Hersteller (`Data/Inverters/Deye/SUN-SG05LP3-EU-SM2.json`), mit `Manufacturer`, `Series`, optional `Datasheet file` und den Leistungsklassen in `Variants`. Eine Leistungsklasse hat diese Werte (die Namen in den Dateien sind englisch):

- Module: `Manufacturer`, `Model`, `Pmax (W)`, `Vmpp (V)`, `Impp (A)`, `Voc (V)`, `Isc (A)`, `Module efficiency (%)`, die Temperaturkoeffizienten von Pmax, Voc und Isc (`Temperature coefficient of … (%/°C)`), optional `Temperature coefficient of Vmpp (%/°C)`, und der Betriebstemperaturbereich.
- Wechselrichter: `Model`, `Max. DC input power (W)`, `Max. DC input voltage (V)`, `Start voltage (V)`, `MPPT voltage range (V)` (Text wie `"160-650"`), `Nominal DC input voltage (V)`, `Max. input current per MPPT (A)`, `Max. short-circuit current per MPPT (A)`, `MPPT count`, `Max. strings per MPPT` und die optionalen AC- und Batteriewerte (`Battery voltage range (V)`, `Max. battery charge current (A)`, `Max. battery discharge current (A)`, `Battery inputs`).
- Batterien: ein Batteriemodul mit `Model`, `Nominal voltage (V)`, `Operating voltage range (V)`, `Nominal energy (kWh)`, `Max. charge current (A)`, `Max. discharge current (A)` und optional `Nominal capacity (Ah)`, `Usable energy (kWh)`, `Depth of discharge (%)`, `Max. modules in series`, `Max. modules in parallel`.

Die Werte stammen aus den Datenblättern der Hersteller und dürfen Dezimalzahlen sein. Jeder Eintrag wird einzeln geprüft (Wertetypen, Format des MPPT-Bereichs, positive Werte, Voc > Vmpp, Isc ≥ Impp, Hersteller und Modell nicht doppelt). Ungültige Einträge werden übersprungen; übersprungene Einträge und nicht lesbare Dateien stehen in einer Meldung nach dem Start und im Log.

## Einstellungen

- Die Einstellungen liegen in `%LOCALAPPDATA%\AnWa-Solar\settings.json` (Schemaversion 2):
  - `Theme`: `System`, `Light` oder `Dark`
  - `RecentProjects`: die fünf zuletzt geöffneten Projekte
  - `Preferences`: die Einstellungsseite (Sprache, Projekt- und Exportordner, Standardwerte neuer Projekte)
- Die Auslegung (Parameter, Wechselrichter, Strings, Kabel, Batterie) wird im Projekt gespeichert. Die Auslegung, die Versionen vor 0.19.0 in `settings.json` hielten, wird zum ersten Projekt.
- Änderungen werden automatisch gespeichert, spätestens 0,5 s nach der letzten Änderung und beim Schließen des Fensters. Die Datei wird atomar geschrieben.
- Eine nicht lesbare `settings.json` bleibt als `settings.json.invalid-<Zeitstempel>` erhalten, und die Standardwerte werden verwendet.
- Ältere Einstellungen werden automatisch übernommen: `settings.json` der Schemaversion 1 (Versionen 0.5.0 und 0.6.0) wird beim ersten Start umgewandelt, und ohne `settings.json` werden die Werte einmalig aus der `appsettings.json` neben der Programmdatei importiert, in der Versionen bis 0.4.0 sie speicherten.
- `appsettings.json` neben der Programmdatei enthält nur Vorgaben des Programms und wird nie geschrieben: `AnWaSolar:Markdown:UseAdvancedExtensions` (schaltet Tabellen und Formeln im Bericht ein, Standard `true`) und optional `AnWaSolar:LogDirectory`.

### Anderer Datenordner

Die Umgebungsvariable `ANWA_SOLAR_DATA` ersetzt den Datenordner `%LOCALAPPDATA%\AnWa-Solar` (Einstellungen, Projekte, eigene Stammdaten, Logs, WebView2-Daten), zum Beispiel für Screenshots mit Demodaten oder für Testläufe, die die echten Projekte nicht berühren dürfen. Fehlt der Ordner, wird er angelegt. Der Wert muss ein vollständiger Pfad sein und darf Variablen wie `%USERPROFILE%` enthalten. Ist der Ordner nicht verwendbar, meldet AnWa-Solar das und startet nicht; es verwendet nie stattdessen deine normalen Daten. Nur für eine PowerShell-Sitzung gesetzt:

```powershell
$env:ANWA_SOLAR_DATA = "D:\Demo\AnWa-Solar"
& "C:\Program Files\AnWa-Solar\AnWa-Solar.exe"
```

Ein auf der Einstellungsseite gewählter Projektordner und ein konfiguriertes `AnWaSolar:LogDirectory` haben für die Projekte und die Logs weiterhin Vorrang; ein neuer Datenordner beginnt ohne gewählten Projektordner.

## Logs

- Strukturierte JSONL-Dateien in `%LOCALAPPDATA%\AnWa-Solar\logs`, eine Datei pro Tag (Ordner mit `AnWaSolar:LogDirectory` einstellbar).
- Lese- und Schreibfehler werden protokolliert; das Programm zeigt eine kurze Meldung, wo du handeln musst.

## Design

- Designbibliothek `AnWaSoft.Design.Wpf` von AnWa-Soft (Farben, eigene Titelleiste, Karten, Statusstile, Meldungsdialog, Dienst für helles, dunkles und System-Design) auf Material Design 3 mit MaterialDesignThemes. `src/AnWaSolar.App/Resources/Theme.xaml` ergänzt nur das Programmsymbol und verbindet die Ergebniszustände mit den Statusstilen.
- Referenzdesign: [MaterialDesign3.Demo.Wpf](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/tree/master/src/MaterialDesign3.Demo.Wpf).

## Architektur

- `src/AnWaSolar.Core`: Modelle, Stammdaten (`JsonDataStore`), Stringberechnung (`Calculation/StringCalculator`), Ergebnistexte und Darstellung (`ResultPresenter`), Markdown-Bericht, Einstellungen (`SettingsService`) und der JSONL-Logger, ohne WPF-Verweise. Die Live-Ergebnisse und der Bericht verwenden dasselbe Berechnungsergebnis.
- `src/AnWaSolar.App`: WPF-Programm (Fenster auf `ChromeWindow` der Designbibliothek, Dependency Injection mit Microsoft.Extensions.Hosting). Berichtsvorschau und Handbuch teilen sich eine WebView2-Einrichtung.
- `docs/manual`: Benutzerhandbuch (Markdown und `toc.json`), in die Programmdatei eingebettet; `ManualIndex` in Core baut den Seitenbaum und die Suche.
- `tests/AnWaSolar.Core.Tests`: xUnit-Tests für Core.
- `installer/AnWaSolar.Installer`: MSI-Projekt mit WiX 5; `tools/Build-Installer.ps1` baut die MSI (siehe [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md)).
- Die Version steht nur in `Directory.Build.props` und erscheint im Titel des Hauptfensters; die Paketversionen sind in `Directory.Packages.props` festgelegt.

## Ausblick

- Zurzeit sind keine weiteren Meilensteine geplant; siehe [docs/IMPLEMENTATION_PLAN.md](docs/IMPLEMENTATION_PLAN.md) (englisch).

## Lizenz

GNU General Public License v3.0, siehe [LICENSE](LICENSE).

Software von Dritten: Die Berichtsvorschau verwendet [KaTeX](https://katex.org/) 0.19.1 (MIT-Lizenz), ausgeliefert in `src/AnWaSolar.App/Assets/katex` mit seiner Lizenz.
