# Transport Statistics+

Read-only public transit statistics, route load strips, transfer counts, and per-save rolling history for **Cities: Skylines**.
No Harmony patches and no simulation overrides. Safe to add or remove mid-save, and designed to sit alongside line managers like Improved Public Transport 4 or Transport Lines Manager.

## Features
- **Summary tab:** Recurring line notes (crowding, bunching, slow speeds, left-behind events, and multi-day ridership trends).
- **Stats tab:** Line table with speed, headway, bunching CV, peak load, left-behind counts, and farebox recovery (`Day` / `Night` / `All`).
- **Line Drill-Down:** Color-coded route load strip with live vehicle dots (click any dot or stop to focus the camera).
- **Transfers & Problem Stops:** Tracks riders transferring within 3 sim minutes / 450 m and stops where riders are getting left behind or timing out.
- **Save persistence:** Compact per-city rolling history saved inside your `.crp`.
- **Hotkey & UI:** `Ctrl+Shift+T` to toggle. Optional UnifiedUI support, plus a draggable fallback button.

## Building from source
Requires Windows with .NET Framework 3.5 (`csc.exe`) and a local Cities: Skylines install.

```powershell
.\build.ps1            # builds TransportStatisticsPlus.dll
.\build.ps1 -Install   # also copies it to Addons\Mods\TransportStatisticsPlus
