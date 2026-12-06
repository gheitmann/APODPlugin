# Notice and provenance

This repository is a patched build of the open-source APOD plugin:

- Upstream: <https://github.com/Mediaportal-Plugin-Team/APODPlugin>
- Upstream licence: GNU GPL v3
- Original plugin author: jmbillings
- Skin layouts and plugin skeleton are derived from the upstream project.

Changes in this repository:

- The downloader reads the official NASA APOD feed
  `https://science.nasa.gov/feed/apod-basic/` instead of scraping the retired
  HTML page.
- The window requests the feed on load and clears the wait cursor on errors.
- The plugin is built as AnyCPU for MediaPortal 1.39 x64.
- A DefaultWideHD layout and a generic fallback were added.

The plugin binary is built from the sources in `Source/`.
