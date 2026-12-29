### 4. `CHANGELOG.md`
```markdown
# Changelog

## v0.1.6-beta — 2026-12-21
- Added per-save rolling history persistence inside `.crp` files.
- Updated UI labels (`Summary`, `Stats`, `Problem Stops`, `Left Behind`, `Line Info`).
- Fixed duplicate `StatsCollector` splice bug in build patcher.

## v0.1.7-beta — 2026-12-21
- Prevent accidental data loss by requiring confirmation (two-click or Shift+click) on Reset stats and Erase saved stats, and clearing staged save data alongside in-memory stats.
- Split summary's streak evaluation into separate All, Day, and Night phase streaks so Day/Night filters reflect their own recurring issues rather than All totals.
- Remove unused fingerprint/position dead code and add a Save Data readout (saved byte size, restored line count, and Erase saved stats) in Mod Options.
- Bump SaveFormatVersion to 2 for per-phase streaks and migrate v1 saves on load instead of dropping older city history.

## v0.1.8 — 2026-12-25
- Hardened save-data restoration with stricter chunk-boundary validation and transfer-footer integrity checks; incomplete or invalid data is no longer committed.
- Fixed stale incoming transfer references after line topology changes and recalculate affected hub transfer totals.
- Clear pending alight records associated with outdated line topology.
- Added a `uint` wraparound guard to `PruneRecentLeftBehindEvents` to prevent tick-age underflow.

## v0.1.9 — 2026-12-26
- Reset trend streak counters (`ConsecutiveSurgeDays`, `ConsecutiveDropDays`, `LastTrend*`) on preset changes in `StatsCollector.ResetStreaks()` to prevent stale alerts (or recompute from the 14-day `History` ring buffer).
- Fixed `DecayMetricsIfDue()` boardings decay asymmetry by decoupling cumulative boardings from decaying farebox windows or decaying on a consistent time basis.
- Refined left-behind detection on shared curbs (+3.5 m) to reduce false positives and flag co-located stops in `Problem Stops`.
- Bumped save format to v3: dropped the unused `MaxSavedTransfers` footer (retaining v1/v2 migration readers), reused a single scratch list during serialization to avoid per-stop allocations, and stored transfer counts as float/fixed-point to eliminate `RoundTransfer()` drift across save/reload cycles.
- Reduced sim-thread overhead by moving `PruneRecentLeftBehindEvents` to `StepSlow`, throttling `ScanDepotUpkeep()` to ~1800–3600 ticks unless line/building counts change, and clamping `StepFast` cost accrual spikes to a ceiling rather than resetting `deltaTicks` to `16u`.
- Added a one-time warning when a line exceeds 256 stops (where topology walks and serialization truncate/skip it).
- Passed `TimeFilter` inside `FullSnapshot` so `QuoteEngine.GenerateNotes(snap)` matches the rendered snapshot rather than reading `Settings.Filter` directly.
- Updated `RenderMayorView` to use measured `UILabel.height` for card sizing and wired `onClick` handlers on `From`/`To` cells in `RenderAnalystTransfers`.

## v0.2.0 — 2026-12-26
- Added city-wide transport analytics with network-level statistics, district rankings, financial metrics, and car dependency indicators.
- Added historical charts with selectable metrics for boardings, net profit, transfers, and left-behind events.
- Added CSV export functionality for statistical data.
- Added line search by name or ID and sortable columns to improve navigation across larger transport networks.
- Expanded financial analysis and historical performance tracking.
- Reworked UI navigation, chart controls, tooltips, and layout consistency.
- Improved statistics accuracy, simulation-thread performance, and save-data reliability.

## v0.3.0 — 2026-12-29
- Implemented localization through external UTF-8 `.txt` and `.properties` files with 385 translatable strings.
- Added automatic game language detection, manual language selection, and persistent language preferences.
- Implemented dynamic language discovery and native language names based on locale filenames.
- Added per-string English fallback and placeholder validation for incomplete or incompatible translations.
- Added British English and partial Simplified Chinese localization.
- Integrated Crowdin for community translations, including a contribution button in Mod Options.
- Enabled distribution of new language packs without recompiling the mod.
