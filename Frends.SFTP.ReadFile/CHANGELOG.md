# Changelog

## [4.1.0] - 2026-12-15

### Important

- This package adds migration file (migration.json) for automatic migration. At the time of writing, this Frends feature is not available and will be added in a future Frends release.

## [4.0.0] - 2026-11-09 (UNLISTED, use 4.1.0)

> This version has been unlisted from the official NuGet feed and is no longer available for new installations or upgrades.
> Please use 4.1.0 instead. Existing 4.0.0 installations can remain as they are.

### Changed

- **[Breaking Change]** Renamed the `HostKeyAlgorithms.nistp256`, `nistp384`, and `nistp521` enum values to `Nistp256`, `Nistp384`, and `Nistp521`.

### Added

- Added `Success` and `Error` properties to the result. The task can now return `Success = false` with error details in `Error` or throw actual error.
- Added the option `ThrowErrorOnFailure` (default is true) how to handle errors and `ErrorMessageOnFailure` to optionally add custom error message.
- Updated SSH.NET to 2026.0.0, which includes security fixes.

## [3.2.0] - 2026-10-21

### Changed

- An empty or unknown encoding name now gives a clear error message ("Unknown encoding: '...'") instead of the default .NET message.

## [3.1.0] - 2026-02-05

### Added

- Added support for binary files

## [3.0.0] - 2026-01-27

### Changed

#### Breaking changes!

- Updated dependency SSH.NET to the newest version 2025.1.0.
- Drop DSS support

## [2.4.0] - 2026-01-13

### Fixed

- Operation timeout is now using the Connection.ConnectionTimeout parameter.

## [2.3.0] - 2025-01-10

### Fixed

- Fixed issue with ConnectionInfoBuilder having static properties for connection and input parameters which lead to Task
  not being thread safe.

## [2.2.0] - 2024-08-19

### Updated

- Updated Renci.SshNet library to version 2024.1.0.

## [2.1.0] - 2023-12-22

### Updated

- [Breaking] Updated dependency SSH.NET to the newest version 2023.0.0.

### Changed

- Changed connection info builder to create the connection info as it's done in DownloadFiles.
- [Breaking] Changed PrivateKeyFilePassphrase parameter to PrivateKeyPassphrase and enabled it when PrivateKeyString was
  used.

## [2.0.1] - 2022-12-01

### Updated

- Updated dependency Microsoft.Extensions.DependencyInjection to the newest version.

## [2.0.0] - 2022-11-09

### Added

- Added keyboard authentication method
- [Breaking] Added parameter for keyboard authentication
- Added more tests e.g. Serverfingerprint tests
- Added System.Text.CodePages NuGet to the project
- Added ConnectionInfoBuilder
- Added HostKeyAlgorithm enum

## [1.0.2] - 2022-06-23

### Changed

- Changed the main method to read from a file.
- Updated tests

## [1.0.1] - 2022-06-20

### Changed

- SSH.NET version upgrade from 2020.0.1 to 2020.0.2

## [1.0.0] - 2022-03-25

### Added

- Initial implementation
