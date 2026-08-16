# TagBites.IO.WinDrive

[![Nuget](https://img.shields.io/nuget/v/TagBites.IO.WinDrive.svg)](https://www.nuget.org/packages/TagBites.IO.WinDrive/)
![.NET 8.0 Windows](https://img.shields.io/badge/.NET-8.0--windows-512BD4)
[![License](https://img.shields.io/github/license/TagBites/TagBites.IO.WinDrive)](https://github.com/TagBites/TagBites.IO.WinDrive/blob/master/LICENSE.md)

Mount any [TagBites.IO](https://github.com/TagBites/TagBites.IO) file system - local disk, FTP, ZIP, Dropbox, S3, a virtual composed tree, etc. - as a real Windows drive letter, using [Dokan](https://github.com/dokan-dev/dokany).

Requires the [Dokan driver](https://github.com/dokan-dev/dokany/releases) to be installed on the machine, and targets `net8.0-windows`.

## Install

```
dotnet add package TagBites.IO.WinDrive
```

Targets `net8.0-windows`. Depends on `DokanNet` and the Dokan driver.

## Usage

```csharp
using TagBites.IO;

var directory = FileSystem.Local.GetDirectory("/some/folder");

using var drive = new WinDrive(directory)
{
    MountPoint = "V:\\", // or a folder path on an NTFS partition
    IsReadOnly = false
};
drive.Mount();

// ... drive is now browsable as V:\ ...

drive.Dismount();
```

Because it wraps a regular `FileSystem`, any TagBites.IO-backed storage can be mounted the same way - swap `FileSystem.Local` for an FTP, S3 or ZIP file system to expose that storage as a Windows drive instead.

`AccessDenyFiles` / `AccessDenyProcesses` let you block specific file names or processes (e.g. antivirus scanners, thumbnail generators) from touching the mounted drive.

## Capabilities

- Mounts any `TagBites.IO` file system as a Windows drive letter, so its capabilities are whatever the mounted file system reports.
- Requires the Dokan driver installed on the machine.
- The mount is visible to every process in the Windows session - see [SECURITY.md](SECURITY.md).

## Links

- [Changelog](https://github.com/TagBites/TagBites.IO.WinDrive/blob/master/CHANGELOG.md)
- [Security policy](https://github.com/TagBites/TagBites.IO.WinDrive/blob/master/SECURITY.md)
- [License (Apache-2.0)](https://github.com/TagBites/TagBites.IO.WinDrive/blob/master/LICENSE.md)
