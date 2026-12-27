# Changelog

## [0.6.9-rocklist.20] - 2026-12-27

### Fixed

- Recover timed lyrics when vocal charts leave instrument values blank.

## [0.6.9-rocklist.19] - 2026-12-18

### Fixed

- Seeking while paused and then exiting a song no longer briefly reports that playback resumed.

## [0.6.9-rocklist.18] - 2026-11-27

### Added

- Index songs and timed vocals from RS Extended Range charts, including earlier rs7string charts, with the updated PSARC parser.

## [0.6.9-rocklist.17] - 2026-11-03

### Fixed

- Remastered multiplayer accepts validated primary player records when secondary paths are unavailable, while retaining counter, identity, alias, timer, and conflicting-read guards. Learn & Play validation is unchanged.

- Multiplayer song details and duration can resolve from both arrangement IDs in the local memory cache when a preview is missing or stale. Ambiguous matches remain unresolved.

### Tests

- Added private typed-memory capture replay through the real reader and state tracker, plus regressions for Remastered validation and rejection of unsafe reads.

## [0.6.9-rocklist.16] - 2026-11-02

### Fixed

- Continue loading readable arrangements and songs when a package contains empty, missing, or malformed arrangement assets or manifests.
- Keep a completely unreadable package marked as a scan failure.

## [0.6.9-rocklist.15] - 2026-09-16

### Added
- Optional experimental profile observation for applications that start watching
  before Rocksmith login, with separate highlighted and observed login identities.
- A standalone read-only profile reader and optional Sniffer snapshots, with
  unknown results when identity cannot be established reliably.

### Improved

- Experimental multiplayer and profile observation are available for both
  Remastered and Learn & Play. Remastered is available for community testing;
  live validation has been performed on Learn & Play.

## [0.6.9-rocklist.14] - 2026-09-11

### Added

- Opt-in experimental multiplayer snapshots on the validated Learn & Play build,
  with shared playback timing, separate player counters, calculated accuracy and
  retained results. Existing single-player events remain separate.
- Read-only standalone reader, lifecycle regression tests and public API examples.

## [0.6.9-rocklist.13] - 2026-09-01

### Added

- Song-selection diagnostics now distinguish cache misses, invalid cached
  details, and mismatched cached song IDs without exposing song metadata or
  local file paths.

## [0.6.9-rocklist.12] - 2026-08-18

### Added

- Song-library diagnostics now identify skipped files and readable failure
  reasons locally, keep aggregate reason counts available to host applications,
  and support rescanning after files are repaired or replaced.

### Fixed

- A file that succeeds on a later attempt is removed from the current skipped
  file count instead of leaving a stale library warning.

## [0.6.9-rocklist.11] - 2026-08-09

### Changed

- Existing PSARC libraries now begin scanning without waiting on every file,
  while new and recently changed files still wait until they are stable.

## [0.6.9-rocklist.10] - 2026-08-08

### Changed

- PSARC library scans now identify complete, stable files with a lowercase
  SHA-256 fingerprint. The legacy MD5 helper remains available for existing
  RockSniffer integrations.

## [0.6.9-rocklist.9] - 2026-08-07

### Changed

- Large PSARC library scans now use a fixed worker pool, keeping memory use
  bounded even when folders contain thousands of files.

## [0.6.9-rocklist.8] - 2026-08-06

### Fixed

- An unrecognized selected song now clears the previous song details instead
  of leaving applications with a stale title.
- Song-start events now require the resolved song details to match Rocksmith's
  current song ID.

## [0.6.9-rocklist.7] - 2026-08-05

### Added

- Added a reusable, process-independent PSARC library indexer for applications
  that manage multiple local song folders.
- Library scans reuse unchanged local records, isolate missing folders and
  unreadable files, avoid linked-directory loops, and support cancellation and
  bounded parallel work.

## [0.6.9-rocklist.6] - 2026-07-31

### Fixed

- Stopping or replacing a reader now cancels its pending song-library scan so
  old scans do not continue consuming disk and processor time in the
  background.

## [0.6.9-rocklist.5] - 2026-07-29

### Added

- Added privacy-safe runtime diagnostics for memory reads, song resolution, and
  song-library scanning so host applications can detect and recover from
  stalled readers.

## [0.6.9-rocklist.4] - 2026-07-28

### Fixed

- PSARC scanning now waits for downloads to finish before reading them and no
  longer prevents browsers from replacing temporary download files.

## [0.6.9-rocklist.3] - 2026-07-17

### Added

- Added diagnostic candidates for the community-reported multiplayer song
  timer pointer in both possible offset orders.

### Fixed

- Multiplayer diagnostic values now refresh on every readout instead of
  becoming stale when the ordinary song timer is unavailable.

## [0.6.9-rocklist.2] - 2026-07-14

### Added

- Added diagnostic-only multiplayer evidence to each memory readout without
  changing the existing Sniffer state machine.
- Multiplayer readouts now sample both arrangement-ID pointer chains and report
  which candidates are structurally valid.
- Multiplayer readouts now report Learn a Song and Score Attack note-data
  validity and the selected note-data source for captured sessions.

### Changed

- This revision matches the RockSnifferLib source shipped with RockList
  Desktop 0.1.0-beta.19.

## [0.6.9-rocklist.1] - 2026-07-14

### Added

- Published the RockList-maintained baseline fork based on PoizenJam 0.6.9.
- Documented the library's lineage, build layout, contribution expectations,
  multiplayer status, upstream maintenance, and RockList vendor workflow.
- Added a Windows and .NET 8 build check using the PSARC library revision used
  by RockList Desktop.

### Included upstream work

- PoizenJam RockSnifferLib 0.6.9 lifecycle, pause, completion, arrangement, and
  multiplayer-state foundations.
