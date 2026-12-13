"""Build the four ordered translation tables used by the plugin."""
import json
from pathlib import Path
import struct

root = Path(__file__).resolve().parents[1]
output = root / "out/mod/BepInEx/plugins/SailwindRU/dictionary.lang"
output.parent.mkdir(parents=True, exist_ok=True)


def unique_pairs(items):
    result = dict(items)
    if len(result) != len(items):
        raise ValueError("Duplicate translation key")
    return result


with output.open("wb") as stream:
    def integer(value):
        stream.write(struct.pack("<i", value))

    integer(1)
    for name in ("exact", "patterns", "fragments", "terms"):
        path = root / "translations" / (name + ".json")
        table = json.loads(path.read_text(encoding="utf-8-sig"), object_pairs_hook=unique_pairs)
        print(name, len(table))
        integer(len(table))
        for key, value in table.items():
            for field in (key, value):
                data = field.encode("utf-8")
                integer(len(data))
                stream.write(data)
