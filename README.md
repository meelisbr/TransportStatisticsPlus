# Transport Statistics+

Read-only public transit analytics, route load visualization, financial statistics, transfer tracking, and historical data for **Cities: Skylines**.

No Harmony patches or simulation overrides. Safe to add or remove mid-save, and designed to coexist with line managers such as Improved Public Transport 4 and Transport Lines Manager.

## Features
- **Summary:** Recurring alerts for crowding, bunching, slow speeds, excessive headways, left-behind riders, and multi-day ridership trends.
- **City Analytics:** Network-wide transport statistics, district rankings, financial performance, and car dependency indicators.
- **Line Statistics:** Searchable, sortable line table with speed, headway, bunching CV, peak load, left-behind counts, and farebox recovery (`Day` / `Night` / `All`).
- **Historical Charts:** Visualize boardings, net profit, transfers, and left-behind events over time.
- **Line Drill-Down:** Color-coded route load strips with interactive live vehicle markers and stops.
- **Transfers & Problem Stops:** Inter-line transfer tracking, shared-curb indicators, and passenger waiting statistics.
- **CSV Export:** Export collected statistics for external analysis.
- **Save Persistence:** Compact per-city rolling history stored inside `.crp` files, with legacy save-format migration.
- **Customization:** Configurable analysis presets, time filters, and UI settings.
- **Hotkey & UI:** `Ctrl+Shift+T` to toggle. Optional UnifiedUI integration and a draggable fallback button.

## Translations

Help translate Transport Statistics+ on [Crowdin](https://crowdin.com/project/transport-statistics). If your language is currently not on Crowdin, you can translate directly from translations/en-us.txt and create a pull request with the translation file.

[![Crowdin](https://badges.crowdin.net/badge/light/crowdin-on-dark.png)](https://crowdin.com/?utm_term=click-badge-add-on)

## Building from source
Requires Windows with .NET Framework 3.5 (`csc.exe`) and a local Cities: Skylines installation.

```powershell
.\build.ps1           # Builds TransportStatisticsPlus.dll
.\build.ps1 -Install  # Also installs to Addons\Mods\TransportStatisticsPlus
```
