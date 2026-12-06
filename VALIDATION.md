# Validation 1.0.7.0

Date: 2026-12-06

## Build

- `build.ps1` with MediaPortal 1.39 installed.
- `APODPlugin.dll`: assembly version `1.0.7.0`, processor architecture `MSIL` (AnyCPU).
- MPE1: 9 files, 9 unique entries, `PlatformCompatibility=AnyCPU`,
  MediaPortal dependency `1.39.0.0`–`1.99.0.0`.

## Downloader harness

`Tests/test.ps1` compiled the downloader and parsed the current NASA APOD
feed. Because DNS for `science.nasa.gov` was unavailable in this environment,
the feed XML was fetched separately and the image URL was replaced with a local
640x480 JPEG fixture. Result:

```text
TITLE: Parker: Sounds of the Solar Wind
IMAGE: 640x480
INFO: Explanation: What does the solar wind sound like? ...
```

## MPE1 installation

`MpeInstallTest.exe` installed `APODPlugin-1.0.7.0.mpe1` into an isolated
target:

```text
name=APODPlugin
version=1.0.7.0
platform=True
installable=9
files=9
dependency=True
step: install
step: installed
```

The target contains `plugins\Windows\APODPlugin.dll` plus the dedicated skin
files and the generic fallback. The test tool's `MISS` lines are hardcoded
WorldClock expectations and do not belong to this package.

## x64 client load

The isolated MediaPortal 1.39 x64 client logged:

```text
PluginManager: '...\plugins\windows\APODPlugin.dll' file version: 1.0.7.0
```

## Not yet verified

- Interactive opening of window 3355 in the running x64 client.
- Visual layout on DefaultWideHD and the optional skins.
- Live image download from NASA inside the plugin (the feed parsing was
  verified with the real feed; the image transport was verified with a local
  fixture).
