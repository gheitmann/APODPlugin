# APOD for MediaPortal 1.39

Standalone **Astronomy Picture of the Day** window plugin for MediaPortal 1.39.
The plugin is independent of any skin project. **Titan, the MediaPortal 1.39
default skin, is the primary bundled layout**; the stock DefaultWideHD skin
ships its own `APODPlugin.xml`. Backdrop, DefaultWide and Default are included
as optional layouts, every other selectable 1.39 skin gets a dedicated
per-skin layout scaled to its reference resolution, and a generic fallback
covers additional custom skins.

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
- Titan layout first; stock DefaultWideHD layout; optional Backdrop, DefaultWide
  and Default layouts; generic fallback for every other skin

## Install

The release page provides an MPE1 (recommended) and a portable ZIP.

1. Close MediaPortal.
2. Install `APODPlugin-1.0.7.3.mpe1` or copy
   `Plugins\Windows\APODPlugin.dll` to `<MediaPortal>\plugins\windows`.
3. The MPE1 installs `APODPlugin.xml` into the supported skins and a generic
   fallback into other installed skins.
4. Enable **APOD** in the MediaPortal plugins list.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

Requires Windows, .NET Framework 4.x and an installed MediaPortal 1.39.
The build writes `dist\APODPlugin-1.0.7.4-AnyCPU.zip` and
`dist\APODPlugin-1.0.7.4.mpe1` plus SHA256 files.

## Test

```powershell
.\Tests\test.ps1 -Live
```

The harness compiles the downloader and fetches the current NASA feed. It
prints the title, image size and the first part of the explanation. See
`VALIDATION.md` for the recorded build, feed and MPE1 install evidence.

## Version

- Plugin assembly: `1.0.7.3`
- Package: `1.0.7.4` (same plugin binary; per-skin layouts for all 26 selectable 1.39 skins)
- `CompatibleVersion("1.4.0.0")`, `UsesSubsystem("MP.SkinEngine")` and
  `UsesSubsystem("MP.Config")`

## Background

The original investigation is documented in
[`docs/APOD-PLUGIN-FIX.md`](docs/APOD-PLUGIN-FIX.md).

## Licence

GNU GPL v3. See `LICENSE` and `NOTICE.md`.
