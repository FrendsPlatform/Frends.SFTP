# Changelog

## [4.1.0] - 2026-12-15

### Important

- This package adds migration file (migration.json) for automatic migration. At the time of writing, this Frends feature is not available and will be added in a future Frends release.

## [4.0.0] - 2026-11-09 (UNLISTED, use 4.1.0)

> This version has been unlisted from the official NuGet feed and is no longer available for new installations or upgrades.
> Please use 4.1.0 instead. Existing 4.0.0 installations can remain as they are.

### Added

- Added `Success` and `Error` properties to the result. The task can now return `Success = false` with error details in `Error` instead of throwing.
- Added options to return task errors as a result or throw them with a custom message.

### Changed

- **[Breaking Change]** Renamed host key algorithm options to use PascalCase.
- Updated SSH.NET to 2026.0.0 to a release that addresses known security vulnerabilities.

## [3.0.0] - 2026-01-27

### Changed

#### Breaking changes!

- Updated dependency SSH.NET to the newest version 2025.1.0.
- Drop DSS support

## [2.3.0] - 2026-01-13

### Fixed

- Operation timeout is now using the Connection.ConnectionTimeout parameter.

## [2.2.0] - 2025-01-10

### Fixed

- Fixed issue with ConnectionInfoBuilder having static properties for connection and input parameters which lead to Task
  not being thread safe.

## [2.1.0] - 2024-08-19

### Updated

- Updated Renci.SshNet library to version 2024.1.0.

## [2.0.0] - 2024-01-03

### Updated

- [Breaking] Updated dependency SSH.NET to the newest version 2023.0.0.

### Changed

- Changed connection info builder to create the connection info as it's done in DownloadFiles.
- [Breaking] Changed PrivateKeyFilePassphrase parameter to PrivateKeyPassphrase and enabled it when PrivateKeyString was
  used.

## [1.0.0] - 2023-05-23

### Added

- Initial implementation
