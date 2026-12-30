## Does the string fit the inverter?

How many modules can you connect in series, and will the inverter cope with the voltage on a freezing morning? AnWa-Solar checks the strings of every MPPT input against the limits of the inverter: voltage, current, power and MPPT range, over the whole temperature range of the cells. You see the result at once when you move a slider. It also covers grid connection, cables, fuses, battery and a report that you can pass on.

## What it does

**Designing strings**

- **String calculation:** For every MPPT you choose the module, the modules per string and the parallel strings. A bar shows the voltage window, a table shows every value with its limit.
- **Allowed number of modules and notes:** The allowed range is marked on the slider. When a limit is violated, a note says by how much and what to change.
- **Temperature and safety margin:** You set the lowest and highest cell temperature. The margin tightens every limit of the inverter.
- **Switching off an MPPT:** An input can be left out of the calculation without losing its values.

**Grid, cables and battery**

- **AC side and grid connection:** DC/AC ratio, unbalanced load, simplified registration and feed-in limit, with limits that you can adjust. The defaults follow German rules.
- **Cables:** String cables, AC line and battery cables with cross-section, current-carrying capacity and voltage drop. The program picks the cross-section, or you set it and have it checked. The leads of the modules are included.
- **Fuses:** String fuses where they are needed, the AC circuit breaker and battery fuses.
- **Battery storage:** Checks the battery bank against the battery input of a hybrid inverter: voltage, number of modules, currents and energy, with or without a busbar.

**Projects and report**

- **Projects:** Every design is a project of its own with customer, address and note. Changes are saved automatically.
- **Report:** All values, rules and formulas, so that you can check the calculation, as PDF, HTML or Markdown.
- **ZIP export:** Report, available datasheets and project file in one package.

**Modules, inverters and batteries**

- **Included components:** Modules from AIKO, Ja-Solar and Trina, inverters from Deye, batteries from Deye and Felicity.
- **Datasheet import:** Reads the values of a whole series from the PDF of the manufacturer. You see which values were found and check each one before you apply it.
- **Component database:** View, create, change and hide series. Each series can hold a German and an English datasheet.

**Also included**

- **Settings:** Folders for projects and exports, and the defaults that new projects start with.
- **German and English**, light and dark mode, manual in the program with F1.

## Getting started

1. Download the setup and start it. You need Windows 11 (x64); .NET is included. The setup is not signed, so Windows warns about an unknown publisher. Compare the checksum on this page.
2. Create a new project at the start and choose the inverter.
3. Choose a module for every MPPT and set the numbers with the sliders. If your module is missing, import its datasheet.

The report and the manual are shown with the Microsoft Edge WebView2 Runtime, which is part of Windows 11. A newer version replaces the installed one and keeps your projects and settings.

## Data and network

- Projects, settings, your own components and log files are stored in `%LOCALAPPDATA%\AnWa-Solar` on your computer. You can choose another folder for the projects.
- This folder is kept when you uninstall the program. Delete it yourself when you no longer need it.
- AnWa-Solar has no online functions and needs no internet connection. The datasheet import runs on your computer, too. Links open in your browser.

## Limits

- The result is a planning aid and does not replace a qualified electrician.
- The program calculates neither yield nor profitability, and it does not size the battery for your consumption.
- It does not check whether the manufacturers have approved an inverter and a battery for each other.
- The limits for the grid connection depend on your grid operator. Check the defaults before you rely on them.
- The datasheet import can miss values or read them wrongly. Scanned datasheets contain no text; you enter their values by hand.
