# APOD for MediaPortal 1.39

## Original project

- Original repository: https://github.com/Mediaportal-Plugin-Team/APODPlugin
- Original author(s): jmbillings
- Licence: GNU GPL v3
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Standalone **Astronomy Picture of the Day** window plugin for MediaPortal 1.39.
The plugin is independent of any skin project; the window layouts live in the
skin projects. Titan, DefaultWideHD and the other maintained MediaPortal 1.39
skins ship `APODPlugin.xml`; the plugin package provides only the plugin DLL.

This repository is based on the open-source
[Mediaportal-Plugin-Team/APODPlugin](https://github.com/Mediaportal-Plugin-Team/APODPlugin)
(GPLv3). The downloader was changed from the retired NASA HTML page to the
official feed:

```text
https://science.nasa.gov/feed/apod-basic/
```

## Features

- Current APOD image with title and explanation
- Left/right navigation through the recent APOD entries
- `INFO` toggles the explanation overlay
- `Show Text` button toggles the same overlay for remote/mouse users
- AnyCPU, no native dependencies
- Skin-independent; window layouts are maintained by the skins

## Install

The release page provides an MPE1 (recommended) and a portable ZIP.

1. Close MediaPortal.
2. Install `APODPlugin-1.0.7.5.mpe1` or copy
   `Plugins\Windows\APODPlugin.dll` to `<MediaPortal>\plugins\windows`.
3. Use a skin that provides `APODPlugin.xml` (Titan, DefaultWideHD and the
   other maintained MediaPortal 1.39 skins do).
4. Enable **APOD** in the MediaPortal plugins list.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

Requires Windows, .NET Framework 4.x and an installed MediaPortal 1.39.
The build writes `dist\APODPlugin-1.0.7.5-AnyCPU.zip` and
`dist\APODPlugin-1.0.7.5.mpe1` plus SHA256 files.

## Test

```powershell
.\Tests\test.ps1 -Live
```

The harness compiles the downloader and fetches the current NASA feed. It
prints the title, image size and the first part of the explanation. See
`VALIDATION.md` for the recorded build, feed and MPE1 install evidence.

## Version

- Plugin assembly: `1.0.7.3`
- Package: `1.0.7.5` (same plugin binary; the package ships no `%Skin%` files,
  the layouts are maintained in the skin projects)
- `CompatibleVersion("1.4.0.0")`, `UsesSubsystem("MP.SkinEngine")` and
  `UsesSubsystem("MP.Config")`

## Background

The original investigation is documented in
[`docs/APOD-PLUGIN-FIX.md`](docs/APOD-PLUGIN-FIX.md).

## Licence

GNU GPL v3. See `LICENSE` and `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (APODPlugin, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![APODPlugin - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![APODPlugin - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![APODPlugin - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![APODPlugin - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
