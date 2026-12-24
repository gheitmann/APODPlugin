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

## Layouts

The APOD window layouts are maintained by the skin projects, not by this
plugin repository or its packages. Titan, DefaultWideHD and the other
maintained MediaPortal 1.39 skins ship `APODPlugin.xml`; third-party skins can
add their own layout using the control contract above.
