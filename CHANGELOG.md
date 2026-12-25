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
