# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-08-23

### Added
- `WinDrive.Dispose` can be called directly, and `WinDrive.IsDisposed` tells whether the drive has been released.

### Changed
- Targets `net8.0-windows`, previously `net6.0-windows`.
- The license is Apache-2.0, previously MIT.
- Depends on `DokanNet` 2.3.0.3, previously 2.0.5.1.

### Fixed
- `AccessDenyFiles` and `AccessDenyProcesses` were ignored when case-sensitive matching was enabled.
- A process that had exited stayed in the process name cache, so a new process with the same id was matched by the old name.

## [1.2.0] - 2023-02-17

### Added
- First release. Mounts any `TagBites.IO` file system as a Windows drive letter, using Dokan.

[2.0.0]: https://github.com/TagBites/TagBites.IO.WinDrive/compare/1.2.0...2.0.0
[1.2.0]: https://github.com/TagBites/TagBites.IO.WinDrive/releases/tag/1.2.0
