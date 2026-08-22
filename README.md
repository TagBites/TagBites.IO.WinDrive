# TagBites.IO.WinDrive

[![Nuget](https://img.shields.io/nuget/v/TagBites.IO.WinDrive.svg)](https://www.nuget.org/packages/TagBites.IO.WinDrive/)
![.NET 8.0 Windows](https://img.shields.io/badge/.NET-8.0--windows-512BD4)
[![License](https://img.shields.io/github/license/TagBites/TagBites.IO.WinDrive)](https://github.com/TagBites/TagBites.IO.WinDrive/blob/master/LICENSE.md)
[![Downloads](https://img.shields.io/nuget/dt/TagBites.IO.WinDrive.svg)](https://www.nuget.org/packages/TagBites.IO.WinDrive/)

Mount any [TagBites.IO](https://github.com/TagBites/TagBites.IO) file system - local disk, FTP, ZIP, Dropbox, S3, a virtual composed tree, etc. - as a real Windows drive letter, using [Dokan](https://github.com/dokan-dev/dokany).

Requires the [Dokan driver](https://github.com/dokan-dev/dokany/releases) to be installed on the machine, and targets `net8.0-windows`.

## Install

```
dotnet add package TagBites.IO.WinDrive
```

Targets `net8.0-windows`. Depends on `DokanNet` and the Dokan driver.

## Usage

```csharp
var directory = FileSystem.Local.GetDirectory("D:/Files");

using var drive = new WinDrive(directory) { MountPoint = "V:\\" };
drive.Mount(); // "V:\" is browsable in Explorer and any other application

Console.ReadLine(); // Mount returns at once - the drive lives as long as the process
```

Any `DirectoryLink` can be mounted, so the same code exposes an FTP server, an S3 bucket or a ZIP archive as a drive.

Options, the Dokan requirement and limits: [documentation](https://tagbites.com/io/windrive).

## Links

- [Changelog](https://tagbites.com/io/changelog#windrive)
