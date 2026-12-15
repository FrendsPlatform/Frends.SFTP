# Changelog

## [3.1.0] - 2026-12-15

### Important

- This package adds migration file (migration.json) for automatic migration. At the time of writing, this Frends feature is not available and will be added in a future Frends release.

## [3.0.0] - 2026-11-09 (UNLISTED, use 3.1.0)

> This version has been unlisted from the official NuGet feed and is no longer available for new installations or upgrades.
> Please use 3.1.0 instead. Existing 3.0.0 installations can remain as they are.

### Changed
- **[Breaking Change]** The task uses PascalCase host key algorithm names.
- The task now support an `Options` tab with `ThrowErrorOnFailure` and `ErrorMessageOnFailure` properties.
- Updated the task to .NET 8 

### Added
- Added `Success` and `Error` properties to the result. The task can now return `Success = false` with error details in `Error` instead of throwing.
- Added configurable failure handling.

## [2.1.0] - 2026-10-21

### Changed

- An empty or unknown encoding name now gives a clear error message ("Unknown encoding: '...'") instead of the default .NET message.

## [2.0.0] - 2026-01-27

### Changed

#### Breaking changes!

- Updated dependency SSH.NET to the newest version 2025.1.0.
- Drop DSS support

## [1.5.0] - 2026-01-16

### Fixed

- Task can now create nested target directories.

## [1.4.0] - 2026-01-13

### Fixed

- Operation timeout is now using the Connection.ConnectionTimeout parameter.

## [1.3.0] - 2025-01-10

### Fixed

- Fixed issue with ConnectionInfoBuilder having static properties for connection and input parameters which lead to Task
  not being thread safe.

## [1.2.0] - 2024-08-19

### Updated

- Updated Renci.SshNet library to version 2024.1.0.

### Added

- Added more tests.

## [1.1.0] - 2023-12-22

### Updated

- [Breaking] Updated dependency SSH.NET to the newest version 2023.0.0.

### Changed

- Changed connection info builder to create the connection info as it's done in DownloadFiles.
- [Breaking] Changed PrivateKeyFilePassphrase parameter to PrivateKeyPassphrase and enabled it when PrivateKeyString was
  used.

### Added

- Added FileEncoding for file names.

## [1.0.0] - 2023-22-05

### Added

- Initial implementation
