# Frends.SFTP.DownloadFile

[![Frends.SFTP.DownloadFile Main](https://github.com/FrendsPlatform/Frends.SFTP/actions/workflows/DownloadFiles_build_and_test_on_main.yml/badge.svg)](https://github.com/FrendsPlatform/Frends.SFTP/actions/workflows/DownloadFiles_build_and_test_on_main.yml)
![MyGet](https://img.shields.io/myget/frends-tasks/v/Frends.SFTP.DownloadFiles?label=NuGet)
![GitHub](https://img.shields.io/github/license/FrendsPlatform/Frends.SFTP?label=License)
![Coverage](https://app-github-custom-badges.azurewebsites.net/Badge?key=FrendsPlatform/Frends.SFTP/Frends.SFTP.DownloadFiles|main)

Downloads files from SFTP server or through SFTP connection.

## Installing

You can install the task via FRENDS UI Task View or you can find the NuGet package from the following NuGet feed

## Building

### Clone a copy of the repo

`git clone https://github.com/FrendsPlatform/Frends.SFTP.git`

### Build the project

`dotnet build`

### Run tests

With Docker running, run `dotnet test` from the Frends.SFTP.DownloadFiles directory.
The tests load USER, PASS and PASSPHRASE from `Frends.SFTP.DownloadFiles.Tests/.env`
and use Testcontainers to build, start and remove an SFTP server automatically.
PASSPHRASE must match the test private key in `Volumes/ssh_host_rsa_key`.

### Create a NuGet package

`dotnet pack --configuration Release`
