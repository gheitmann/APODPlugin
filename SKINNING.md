# APOD skinning

Window ID: **3355**

| Control | Type | Purpose |
|---:|---|---|
| 0 | image | Explanation background; visible while control 2 has focus |
| 2 | button | Show/hide explanation |
| 4 | image | APOD image; default control |
| 5 | textboxscrollup | Explanation text |
| 6 | textbox | APOD title |

## Notes

- Keep control IDs and types unchanged. The plugin binds them with
  `SkinControl` attributes.
- Control 4 must be able to fill the screen and use `keepaspectratio` if the
  skin wants letterboxing.
- The plugin writes a temporary JPEG and assigns it to control 4; no skin
  texture is required for the APOD image itself.
- The explanation is long; use `textboxscrollup`, not `label` or `textbox`.
- The included `Skins\Generic\APODPlugin.xml` uses the bundled
  `APODPlugin_panel.png` and `hover_apod.png`. It is installed with
  `GenericSkinFile`/`NeverOverwrite`, so dedicated skin files win.

## Included layouts

- `Skins\Titan\APODPlugin.xml` (MediaPortal 1.39 default skin, 1920x1080)
- `Skins\Backdrop\APODPlugin.xml`
- `Skins\DefaultWide\APODPlugin.xml`
- `Skins\Default\APODPlugin.xml`
- Per-skin layouts for all 26 selectable 1.39 skins (`Skins\<skin>\APODPlugin.xml`),
  scaled from the generic layout to each skin's reference resolution; stock
  APOD windows on DefaultWideHD, LCARS and PureVisionHD are never overwritten
  (`NeverOverwrite`). Regenerate with `python tools/generate_skins.py`.
- `Skins\Generic\APODPlugin.xml` (generic fallback for other skins)

The stock MediaPortal 1.39 DefaultWideHD skin already ships its own
`APODPlugin.xml`; the package does not overwrite it. Dedicated per-skin files
win over the generic fallback because their update option is `AlwaysOverwrite`.
