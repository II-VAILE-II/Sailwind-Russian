"""Package only runtime files. Never copy a whole game directory."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import hashlib
import json
import os
import sys
from io import BytesIO

from PIL import Image, ImageDraw, ImageFont

root = Path(__file__).resolve().parents[1]
out = root / "out"
loader = Path(sys.argv[1])
manifest = json.loads((root / "manifest.json").read_text(encoding="utf-8"))
version = manifest["version_number"]
plugin = "BepInEx/plugins/SailwindRU/"
files = [
    "BepInEx/core/Sailwind.Russian.Core.dll",
    "BepInEx/patchers/Sailwind.Russian.Patcher.dll",
    plugin + "Sailwind.Russian.dll",
    plugin + "dictionary.lang",
]
pages = sorted((out / "mod" / plugin / "Textures").glob("*.png"))
assert len(pages) == 17
for page in pages:
    with Image.open(page) as im:
        im.verify()
    size = 4096 if page.name == "sailing manual.png" else 2048
    for line in page.with_suffix(".regions").read_text().splitlines():
        x, y, r, b = map(int, line.split())
        assert 0 <= x < r <= size and 0 <= y < b <= size
    for part in (page, page.with_suffix(".regions")):
        files.append(part.relative_to(out / "mod").as_posix())
mod = {name: out / "mod" / name for name in files}
mod[plugin + "LICENSE.txt"] = root / "LICENSE"


def archive(name, entries):
    dest = out / (name + ".zip")
    with ZipFile(dest, "w", ZIP_DEFLATED, compresslevel=7) as z:
        for folder, source in sorted(entries.items()):
            if isinstance(source, bytes):
                z.writestr(folder, source)
            else:
                z.write(source, folder)
    with ZipFile(dest) as z:
        assert not z.testzip() and sorted(z.namelist()) == sorted(entries)
    print(dest.name, dest.stat().st_size, hashlib.sha256(dest.read_bytes()).hexdigest())


archive(f"Sailwind-Russian-{version}-BepInEx", mod)
# Thunderstore creates its own per-package directory under each loader route.
local = {name.replace(plugin, "BepInEx/plugins/"): path for name, path in mod.items()}
local["manifest.json"] = root / "manifest.json"
local["README.md"] = root / "README.md"
icon = Image.new("RGB", (256, 256), "#0C263A")
draw = ImageDraw.Draw(icon)
font = str(Path(os.environ["WINDIR"]) / "Fonts" / "georgiab.ttf")
draw.ellipse((14, 14, 241, 241), outline="#DAB879", width=4)
draw.polygon([(128, 27), (119, 57), (137, 57)], fill="#DAB879")
draw.text((128, 120), "RU", font=ImageFont.truetype(font, 88), anchor="mm", fill="#FFF6E0")
draw.text((128, 185), "SAILWIND", font=ImageFont.truetype(font, 23), anchor="mm", fill="#DAB879")
buf = BytesIO()
icon.save(buf, format="PNG")
local["icon.png"] = buf.getvalue()
archive(f"Local-SailwindRussian-{version}", local)

if len(sys.argv) > 2 and sys.argv[2]:
    notices = Path(sys.argv[2])
    full = mod.copy()
    for name in ("winhttp.dll", "doorstop_config.ini"):
        full[name] = loader / name
    for name in ("0Harmony", "0Harmony20", "BepInEx", "BepInEx.Harmony", "BepInEx.Preloader",
                 "HarmonyXInterop", "Mono.Cecil", "Mono.Cecil.Mdb", "Mono.Cecil.Pdb",
                 "Mono.Cecil.Rocks", "MonoMod.RuntimeDetour", "MonoMod.Utils"):
        key = f"BepInEx/core/{name}.dll"
        full[key] = loader / key
    text = "Bundled third-party components. Each retains its own license.\n"
    text += "Doorstop 4.5.0 (unmodified). Source and build instructions:\n"
    text += "https://github.com/NeighTools/UnityDoorstop/tree/v4.5.0\n"
    text += "https://github.com/NeighTools/UnityDoorstop/archive/refs/tags/v4.5.0.zip\n"
    for component in ("BepInEx", "BepInEx.Harmony", "HarmonyX", "cecil", "MonoMod", "UnityDoorstop"):
        notice = (notices / (component + ".txt")).read_text(encoding="utf-8-sig")
        assert len(notice) > 950
        text += f"\n\n{component}\n{notice}"
    full[plugin + "THIRD-PARTY-NOTICES.txt"] = text.encode("utf-8")
    archive(f"Sailwind-Russian-{version}-Windows-x64", full)
