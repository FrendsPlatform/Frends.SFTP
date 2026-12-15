# Changelog

## [4.1.0] - 2026-12-15

### Important

- This package adds migration file (migration.json) for automatic migration. At the time of writing, this Frends feature is not available and will be added in a future Frends release.

## [4.0.0] - 2026-11-09 (UNLISTED, use 4.1.0)

> This version has been unlisted from the official NuGet feed and is no longer available for new installations or upgrades.
> Please use 4.1.0 instead. Existing 4.0.0 installations can remain as they are.

### Changed

- **[Breaking Change]** Renamed the NIST elliptic-curve host key algorithm options to PascalCase.

### Added

- Added `Success` and `Error` properties to the result. The task can now return `Success = false` with error details in `Error` instead of throwing.
- Added `ThrowErrorOnFailure` option (default `true`) to choose whether failures throw an exception or are returned in the result.
- Added `ErrorMessageOnFailure` option to specify a custom error message used when a failure occurs.

### Updated

- Updated SSH.NET to 2026.0.0 to address security advisories.

## [3.1.0] - 2026-10-21

### Changed

- An empty or unknown encoding name now gives a clear error message ("Unknown encoding: '...'") instead of the default .NET message.

## [3.0.0] - 2026-01-27

### Changed

#### Breaking changes!

- Updated dependency SSH.NET to the newest version 2025.1.0.
- Drop DSS support

## [2.6.0] - 2026-01-13

### Fixed

- Operation timeout is now using the Connection.ConnectionTimeout parameter.

## [2.5.0] - 2025-10-15

### Added

- Added new Options class with CreateDestinationDirectories property to enable automatic target directory creation

## [2.4.0] - 2025-01-13

### Fixed

- Fixed issue with ConnectionInfoBuilder having static properties for connection and input parameters which lead to Task
  not being thread safe.

## [2.3.0] - 2024-08-19

### Updated

- Updated Renci.SshNet library to version 2024.1.0.

## [2.2.0] - 2024-01-03

### Updated

- [Breaking] Updated dependency SSH.NET to the newest version 2023.0.0.

### Changed

- Changed connection info builder to create the connection info as it's done in DownloadFiles.
- [Breaking] Changed PrivateKeyFilePassphrase parameter to PrivateKeyPassphrase and enabled it when PrivateKeyString was
  used.

## [2.0.1] - 2022-12-01

### Updated

- Updated dependency Microsoft.Extensions.DependencyInjection to the newest version.

## [2.0.0] - 2022-11-10

### Changed

- [Breaking] Added parameters for keyboard-interactive authentication and add new line when appending.
- Fixed overwrite deleting the original file before writing the new file.
- Added keyboard-interactive authentication method.
- Added more tests e.g. Serverfingerprint tests
- Added System.Text.CodePages NuGet to the project
- Added ConnectionInfoBuilder
- Added HostKeyAlgorithm enum

## [1.0.1] - 2022-06-14

### Changed

- Changed the main method to write from stream to a file.
- Updated tests
- Updated Renci.SshNet library

## [1.0.0] - 2022-03-10

### Added

- Initial implementation
