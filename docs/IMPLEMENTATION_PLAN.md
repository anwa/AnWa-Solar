# Implementation Plan

This plan brings AnWa-Solar in line with `AGENTS.md` and then extends it. Each milestone is implemented on its own branch and merged into `main` when the user confirms it is complete; the merge increases the minor version and is tagged (see `AGENTS.md`).

## Overview

**21 done, 0 in progress, 1 partly done, 0 open** (as of 2027-01-02)

### ✅ Done

| No. | Milestone | Since | Steps done | Proof |
|---|---|---|---|---|
| ✅ M1 | [Repository rules](#m1--repository-rules-main-documentation-only) | 2026-11-24, no version of its own | 2 of 2 | commits `5ebd448` and `ca090d2`, contained in tag `v0.3.0` |
| ✅ M2 | [Project structure and build](#m2--project-structure-and-build-refactorproject-structure-v030) | v0.3.0, 2026-11-24 | 6 of 6 | merge `0bf2b7a`, tag `v0.3.0`, [changelog](../CHANGELOG.md#v030-2026-11-24) |
| ✅ M4 | [Settings and logging](#m4--settings-and-logging-featureuser-settings-v050) | v0.5.0, 2026-11-24 | 4 of 4 | merge `e0610db`, tag `v0.5.0`, [changelog](../CHANGELOG.md#v050-2026-11-24) |
| ✅ M5 | [Master data robustness](#m5--master-data-robustness-fixmaster-data-v060) | v0.6.0, 2026-11-24 | 2 of 2 | merge `daf829c`, tag `v0.6.0`, [changelog](../CHANGELOG.md#v060-2026-11-24) |
| ✅ M6 | [English translation](#m6--english-translation-refactorenglish-v070) | v0.7.0, 2026-11-24 | 3 of 3 | merge `516895a`, tag `v0.7.0`, [changelog](../CHANGELOG.md#v070-2026-11-24) |
| ✅ M7 | [Installer and release](#m7--installer-and-release-featureinstaller-v080) | v0.8.0, 2026-11-24 | 4 of 4 | merge `2e707f9`, tag `v0.8.0`, [changelog](../CHANGELOG.md#v080-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M8 | [App icon and report preview](#m8--app-icon-and-report-preview-featurereport-preview-v090) | v0.9.0, 2026-11-24 | 3 of 3 | merge `15065df`, tag `v0.9.0`, [changelog](../CHANGELOG.md#v090-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M9 | [Dark mode, About window and manual](#m9--dark-mode-about-window-and-manual-featuretheme-about-manual-v0100) | v0.10.0, 2026-11-24 | 3 of 3 | merge `e92fe6c`, tag `v0.10.0`, [changelog](../CHANGELOG.md#v0100-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M10 | [Modern user interface](#m10--modern-user-interface-featuremodern-ui-v0110) | v0.11.0, 2026-11-24 | 5 of 5 | merge `fdb97a3`, tag `v0.11.0`, [changelog](../CHANGELOG.md#v0110-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M11 | [AnWa-Soft design library](#m11--anwa-soft-design-library-featuredesign-library-v0120) | v0.12.0, 2026-11-24 | 4 of 4 | merge `7cd51c5`, tag `v0.12.0`, [changelog](../CHANGELOG.md#v0120-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M12 | [Datasheet import](#m12--datasheet-import-featuredatasheet-import-v0130) | v0.13.0, 2026-11-24 | 5 of 5 | merge `a06504d`, tag `v0.13.0`, [changelog](../CHANGELOG.md#v0130-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M13 | [Report export](#m13--report-export-featurereport-export-v0140) | v0.14.0, 2026-11-24 | 3 of 3 | merge `e4c5cde`, tag `v0.14.0`, [changelog](../CHANGELOG.md#v0140-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M14 | [AC side and grid connection](#m14--ac-side-and-grid-connection-featureac-side-v0150) | v0.15.0, 2026-11-24 | 3 of 3 | merge `e2e8cdf`, tag `v0.15.0`, [changelog](../CHANGELOG.md#v0150-2026-11-24), [build record](DEPLOYMENT.md#build-records) |
| ✅ M15 | [Cables and fuses](#m15--cables-and-fuses-featurecables-fuses-v0160) | v0.16.0, 2026-11-25, values confirmed with v0.17.2 | 4 of 4 | merge `133b8e8`, tag `v0.16.0`, [changelog](../CHANGELOG.md#v0160-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M16 | [Battery storage compatibility](#m16--battery-storage-compatibility-featurebattery-v0170) | v0.17.0, 2026-11-25 | 3 of 3 | merge `4a3baca`, tag `v0.17.0`, [changelog](../CHANGELOG.md#v0170-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M17 | [Module leads and battery cables](#m17--module-leads-and-battery-cables-featurecables-extended-v0180) | v0.18.0, 2026-11-25, values confirmed with v0.18.1 | 4 of 4 | merge `3aee52f`, tag `v0.18.0`, [changelog](../CHANGELOG.md#v0180-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M18 | [Projects](#m18--projects-featureprojects-v0190) | v0.19.0, 2026-11-25, PDF in the ZIP fixed with v0.19.1 | 4 of 4 | merge `8be8f88`, tag `v0.19.0`, [changelog](../CHANGELOG.md#v0190-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M19 | [Component series](#m19--component-series-featurecomponent-series-v0200) | v0.20.0, 2026-11-25 | 4 of 4 | merge `01e4f27`, tag `v0.20.0`, [changelog](../CHANGELOG.md#v0200-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M20 | [Component database](#m20--component-database-featurecomponent-database-v0210) | v0.21.0, 2026-11-25 | 3 of 3 | merge `8c7fde4`, tag `v0.21.0`, [changelog](../CHANGELOG.md#v0210-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M21 | [Settings and German language](#m21--settings-and-german-language-featurelocalization-v0220) | v0.22.0, 2026-11-25 | 3 of 3 | merge `3c562f3`, tag `v0.22.0`, [changelog](../CHANGELOG.md#v0220-2026-11-25), [build record](DEPLOYMENT.md#build-records) |
| ✅ M22 | [Datasheets per language](#m22--datasheets-per-language-featuredatasheet-language-v100) | v1.0.0, 2026-11-25 | 3 of 3 | merge `a029245`, tag `v1.0.0`, [changelog](../CHANGELOG.md#v100-2026-11-25), [build record](DEPLOYMENT.md#build-records) |

### 🔨 In progress

No milestone is in progress.

### 🔶 Partly done

| No. | Milestone | Finished | Missing | Steps done |
|---|---|---|---|---|
| 🔶 M3 | [Calculation core](#m3--calculation-core-featurecalculation-core-v040) | v0.4.0, 2026-11-24: the calculation core with all checks (merge `943f44d`, tag `v0.4.0`, [changelog](../CHANGELOG.md#v040-2026-11-24)) | a test in which the short-circuit current exceeds its limit; the other seven limit checks have one | 4 of 5 |

### Open

No milestone is open.

## M1 – Repository rules (`main`, documentation only)

> ✅ **Done** on 2026-11-24, documentation only, no version of its own.

- [x] `AGENTS.md`, `CLAUDE.md` and this plan
- [x] Remove the prompt tooling of the former chat workflow (`prePrompt.md`, `CreatePrompt.py`, its `.gitignore` entries)

## M2 – Project structure and build (`refactor/project-structure`, v0.3.0)

> ✅ **Done** on 2026-11-24 with v0.3.0.

- [x] Target `net11.0-windows`; `global.json` pins the SDK
- [x] `Directory.Build.props` with `<Version>` as the single version source, `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`; version shown in the main window title and logged at startup
- [x] `Directory.Packages.props` with central package versions (newest stable versions for .NET 11)
- [x] `.editorconfig` and `.gitattributes`
- [x] Split into `src/AnWaSolar.Core`, `src/AnWaSolar.App` and `tests/AnWaSolar.Core.Tests` (xUnit); namespaces match folders
- [x] Checks `dotnet build -warnaserror`, `dotnet test`, `dotnet format --verify-no-changes` pass

## M3 – Calculation core (`feature/calculation-core`, v0.4.0)

> 🔶 **Partly done:** the calculation core with all checks since v0.4.0 (2026-11-24). One test is missing: no test lets the short-circuit current exceed its limit. Nobody works on it now.

- [x] One string calculation in Core that returns a result object (temperature-corrected values, limit checks, allowed module and string ranges, messages); the live results and the report both use it
- [x] Disabled MPPTs are skipped in the report as in the live results
- [x] The report also checks the maximum number of strings per MPPT
- [ ] Tests with worked examples from real datasheets for every check
- [x] Tmin and Tmax are cell temperatures (default Tmax 70 °C); optional VMPP temperature coefficient with the PMAX coefficient as fallback

## M4 – Settings and logging (`feature/user-settings`, v0.5.0)

> ✅ **Done** on 2026-11-24 with v0.5.0. Since v0.19.0 (M18) the parameters and the last selection are saved in the project.

- [x] Parameters and last selection in `%LOCALAPPDATA%\AnWa-Solar\settings.json`, written atomically and debounced; `appsettings.json` keeps only application defaults and is no longer written at runtime
- [x] One-time import of an existing selection from the old `appsettings.json` next to the executable
- [x] File logger serializes concurrent writes
- [x] Remove the committed personal selection from `appsettings.json`

## M5 – Master data robustness (`fix/master-data`, v0.6.0)

> ✅ **Done** on 2026-11-24 with v0.6.0.

- [x] Inverter currents and other datasheet values as decimal numbers
- [x] Invalid entries are skipped individually and reported in the GUI

## M6 – English translation (`refactor/english`, v0.7.0)

> ✅ **Done** on 2026-11-24 with v0.7.0.

- [x] GUI text, log messages, comments and identifiers (for example `Wechselrichter` → `Inverter`)
- [x] Master data property names in English, with a migration of the existing data files and of saved selections
- [x] `README.md` and `CHANGELOG.md` in English; remove the formula experiment from the README

## M7 – Installer and release (`feature/installer`, v0.8.0)

> ✅ **Done** on 2026-11-24 with v0.8.0.

- [x] WiX 5 installer project `installer/AnWaSolar.Installer` with a fixed `UpgradeCode`
- [x] `tools/Build-Installer.ps1`: self-contained win-x64 publish, MSI and SHA-256 in `dist\installer\`
- [x] `docs/DEPLOYMENT.md` with the build recipe and build records
- [x] First release built from its tag in a clean worktree (v0.8.0)

## M8 – App icon and report preview (`feature/report-preview`, v0.9.0)

> ✅ **Done** on 2026-11-24 with v0.9.0.

- [x] Application icon, generated by `tools/New-AppIcon.ps1`, in the executable, the windows and the installer
- [x] Report preview with WebView2 and formula rendering through KaTeX shipped with the application
- [x] All NuGet packages on the newest stable version (checked 2026-11-24; WiX stays on 5 by decision)

## M9 – Dark mode, About window and manual (`feature/theme-about-manual`, v0.10.0)

> ✅ **Done** on 2026-11-24 with v0.10.0.

- [x] Theme System/Light/Dark with a toggle in the top bar, saved in `settings.json`; WebView2 pages follow it
- [x] About window with version, build, runtime, folders, contact and license
- [x] User manual in `docs/manual`, embedded into the executable, shown with WebView2 (page tree, search, links, formulas)

## M10 – Modern user interface (`feature/modern-ui`, v0.11.0)

> ✅ **Done** on 2026-11-24 with v0.11.0.

- [x] Own title bar in all windows (icon, title, window buttons) with an accent line, instead of the Windows title bar
- [x] Main window in two columns: configuration on the left, structured results on the right
- [x] Results per MPPT as cards: status, values at Tmin and Tmax against the effective limits, voltage window, notes
- [x] Overall status and status bar; messages in app-styled dialogs and short confirmations as snackbar
- [x] Selection and parameter dialogs in the same style; manual updated to the new GUI texts

## M11 – AnWa-Soft design library (`feature/design-library`, v0.12.0)

> ✅ **Done** on 2026-11-24 with v0.12.0.

- [x] `AnWaSoft.Design.Wpf` 0.1.0 from the local package feed `D:\Workspace\Claude\Design\packages` (`nuget.config`)
- [x] Palette, title bar window, message dialog and theme service from the library; the own copies are removed
- [x] `Theme.xaml` keeps only AnWa-Solar's window styles and the state bindings of the results
- [x] Installer contains `AnWaSoft.Design.Wpf.dll`

## M12 – Datasheet import (`feature/datasheet-import`, v0.13.0)

> ✅ **Done** on 2026-11-24 with v0.13.0.

- [x] Own master data in `%LOCALAPPDATA%\AnWa-Solar\Data`, merged with the shipped data; an own entry replaces a shipped one with the same manufacturer and model
- [x] PDF datasheet import: text extraction with PdfPig, recognition of module and inverter values, power class or model selection
- [x] Import dialog to check, correct and complete the values; the datasheet is copied to the user data folder
- [x] Datasheet viewer (WebView2) from the selection dialogs and the main window
- [x] Manual page for the import

## M13 – Report export (`feature/report-export`, v0.14.0)

> ✅ **Done** on 2026-11-24 with v0.14.0.

- [x] Report as a single HTML file: formulas rendered, KaTeX style and fonts embedded, light colours, no scripts
- [x] Report as PDF (A4) from the preview with WebView2, header and page numbers
- [x] Export buttons in the report toolbar; manual updated

## M14 – AC side and grid connection (`feature/ac-side`, v0.15.0)

> ✅ **Done** on 2026-11-24 with v0.15.0.

- [x] Inverter AC datasheet values (rated AC power, max. apparent power, rated and max. AC current, phases, grid voltage) in master data and datasheet import
- [x] DC/AC ratio, AC current and grid connection checks with limits set by the user (unbalanced load, system size, feed-in limit)
- [x] Result card and report section

## M15 – Cables and fuses (`feature/cables-fuses`, v0.16.0)

> ✅ **Done** on 2026-11-25 with v0.16.0. The user confirmed the table values with v0.17.2 (2026-11-25).

- [x] Module datasheet value max. series fuse rating, with import
- [x] Standard tables (current-carrying capacity, correction factors, conductivity) as shipped data with sources, values given or confirmed by the user
- [x] Cross-section from current-carrying capacity and voltage drop for DC strings and the AC line; string fuses and AC line protection
- [x] Input dialog, result card and report section with formulas

## M16 – Battery storage compatibility (`feature/battery`, v0.17.0)

> ✅ **Done** on 2026-11-25 with v0.17.0.

- [x] Battery master data with datasheet import; inverter battery values (voltage range, charge and discharge current)
- [x] Compatibility check of the battery bank against the hybrid inverter and usable capacity
- [x] Configuration card, result card, report section and manual page

## M17 – Module leads and battery cables (`feature/cables-extended`, v0.18.0)

> ✅ **Done** on 2026-11-25 with v0.18.0. The user confirmed the battery cable values with v0.18.1 (2026-11-25).

- [x] Module lead values (cross-section, plus and minus length) in the master data and the datasheet import; the user's default when the datasheet states none
- [x] String cable cross-section chosen by the user or automatic; voltage drop including the module leads
- [x] Battery cables with or without busbar, main cable and fuses; battery cable table values entered at the user's request, unconfirmed until checked
- [x] Cable dialog, result card, report and manual

## M18 – Projects (`feature/projects`, v0.19.0)

> ✅ **Done** on 2026-11-25 with v0.19.0. The report as PDF in the ZIP export works reliably since v0.19.1 (2026-11-25).

- [x] Project file in the user data folder with project data, all entries and copies of the master data entries; automatic saving
- [x] Start dialog: last project preselected (Enter), five most recent projects, new project, other project file; migration of the previous design
- [x] Project card (edit, switch, export) and project data in the report
- [x] ZIP export with the report as PDF, the datasheets and the project file

## M19 – Component series (`feature/component-series`, v0.20.0)

> ✅ **Done** on 2026-11-25 with v0.20.0.

- [x] Master data organised in series (manufacturer, series, datasheet, power classes): one JSON file per series in a folder per kind and manufacturer, shipped and own
- [x] Own single-list files of earlier versions converted into series files
- [x] Datasheet import saves a whole series with the chosen power classes
- [x] Selection by manufacturer, inverter type (derived from phases and battery input), series and power class

## M20 – Component database (`feature/component-database`, v0.21.0)

> ✅ **Done** on 2026-11-25 with v0.21.0.

- [x] Window with a tree of kinds, manufacturers and series and an editor with one column per power class
- [x] Create, change, copy and delete own series and power classes; shipped series are saved as own copies
- [x] Attach and show datasheets; import from the window

## M21 – Settings and German language (`feature/localization`, v0.22.0)

> ✅ **Done** on 2026-11-25 with v0.22.0.

- [x] Settings page: language, theme, projects and export folder, defaults of new projects
- [x] German texts for windows, results and report (`Localization/de.json`), numbers and dates in the language's format; the language applies after a restart
- [x] German user manual in `docs/manual/de`, links checked in both languages

## M22 – Datasheets per language (`feature/datasheet-language`, v1.0.0)

> ✅ **Done** on 2026-11-25 with v1.0.0.

- [x] A series keeps a German and an English datasheet
- [x] Import and component database attach a datasheet with its language
- [x] Viewer and project export use the datasheet of the current language, otherwise the only one
