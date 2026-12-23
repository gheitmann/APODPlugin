#!/usr/bin/env python3
"""Generate per-skin APODPlugin.xml layouts for all selectable 1.39 skins.

All layouts use the same control contract as Skins/Generic/APODPlugin.xml,
scaled to each skin's reference resolution. Skins with their own dedicated
hand-tuned layout (Titan, Backdrop) are not touched.
"""
import json
import os
import pathlib
import xml.etree.ElementTree as ET

ROOT = pathlib.Path(__file__).resolve().parent.parent
MATRIX = pathlib.Path(r"C:\OpenCode\mp-tools\audit\skin_plugin_matrix.json")
SKINS = ROOT / "Skins"
KEEP = {"Titan", "Backdrop"}

TEMPLATE = """<?xml version="1.0" encoding="utf-8" standalone="yes"?>
<window>
  <id>3355</id>
  <defaultcontrol>4</defaultcontrol>
  <allowoverlay>no</allowoverlay>
  <controls>
    <control>
      <description>Background</description>
      <type>image</type>
      <id>3</id>
      <posX>0</posX>
      <posY>0</posY>
      <width>{W}</width>
      <height>{H}</height>
      <texture>-</texture>
      <visible>no</visible>
    </control>
    <control>
      <description>APOD image</description>
      <type>image</type>
      <id>4</id>
      <posX>0</posX>
      <posY>0</posY>
      <width>{W}</width>
      <height>{H}</height>
      <keepaspectratio>yes</keepaspectratio>
      <onup>2</onup>
      <ondown>2</ondown>
    </control>
    <control>
      <description>Title</description>
      <type>textbox</type>
      <id>6</id>
      <posX>0</posX>
      <posY>{title_y}</posY>
      <width>{W}</width>
      <height>{title_h}</height>
      <font>font16</font>
      <textcolor>ffffffff</textcolor>
      <textalign>center</textalign>
      <colordiffuse>ffffffff</colordiffuse>
    </control>
    <control>
      <description>Info background</description>
      <type>image</type>
      <id>0</id>
      <posX>{panel_x}</posX>
      <posY>{panel_y}</posY>
      <width>{panel_w}</width>
      <height>{panel_h}</height>
      <texture>APODPlugin_panel.png</texture>
      <animation effect="fade" start="0" end="100" time="1000" reversible="true">visiblechange</animation>
      <visible>control.hasfocus(2)</visible>
    </control>
    <control>
      <description>Info</description>
      <type>textboxscrollup</type>
      <id>5</id>
      <posX>{text_x}</posX>
      <posY>{text_y}</posY>
      <width>{text_w}</width>
      <height>{text_h}</height>
      <font>font12</font>
      <textcolor>ffffffff</textcolor>
      <colordiffuse>ffffffff</colordiffuse>
      <seperator>--------------------------------</seperator>
      <scrollStartDelaySec>10</scrollStartDelaySec>
      <animation effect="fade" start="0" end="100" time="1000" reversible="true">visiblechange</animation>
      <visible>control.hasfocus(2)</visible>
    </control>
    <control>
      <description>Show Text</description>
      <type>button</type>
      <id>2</id>
      <posX>{btn_x}</posX>
      <posY>{title_y}</posY>
      <width>{btn_w}</width>
      <height>{btn_h}</height>
      <label>Show Text</label>
      <font>font12</font>
      <textureFocus>hover_apod.png</textureFocus>
      <textcolor>ffffffff</textcolor>
    </control>
  </controls>
</window>
"""


def main():
    data = json.load(open(MATRIX, encoding="utf-8"))
    made = 0
    for item in data["skins"]:
        skin = item["skin"]
        if skin in KEEP:
            continue
        w, h = [int(x) for x in item["resolution"].split("x")]
        sx, sy = w / 1920.0, h / 1080.0
        r = lambda v, s: max(1, int(round(v * s)))
        body = TEMPLATE.format(
            W=w, H=h,
            title_y=r(24, sy), title_h=r(120, sy),
            panel_x=r(30, sx), panel_y=r(760, sy),
            panel_w=w - r(60, sx), panel_h=r(290, sy),
            text_x=r(60, sx), text_y=r(785, sy),
            text_w=w - r(120, sx), text_h=r(240, sy),
            btn_x=w - r(260, sx), btn_w=r(220, sx), btn_h=r(52, sy),
        )
        d = SKINS / skin
        (d / "Media").mkdir(parents=True, exist_ok=True)
        (d / "APODPlugin.xml").write_text(body, encoding="utf-8")
        for asset in ("APODPlugin_panel.png", "hover_apod.png"):
            src = SKINS / "Generic" / "Media" / asset
            target = d / "Media" / asset
            target.write_bytes(src.read_bytes())
        made += 1
        print("generated", skin, "%dx%d" % (w, h))
    print("total", made)


if __name__ == "__main__":
    main()
