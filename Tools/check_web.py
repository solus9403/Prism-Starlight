"""Check Pages payload before publishing, using only Python's standard library."""
from pathlib import Path
import gzip

root = Path(__file__).resolve().parents[1] / "docs"
prefix = root / "Build" / "Starlight"
for part in ("index.html", "player.js", "night.png", "Build/Starlight.loader.js"):
    if not (root / part).stat().st_size:
        raise ValueError(part)
for suffix, magic in [(".data.unityweb", b"UnityWebData"), (".wasm.unityweb", b"\0asm"),
                      (".framework.js.unityweb", b"")]:
    path = prefix.with_suffix(suffix)
    with gzip.open(path) as data:
        if not data.read(64).startswith(magic):
            raise ValueError(f"unexpected payload in {path}")
        while data.read(1024 * 1024):
            pass  # Stream to EOF to verify the gzip checksum.
    print(path.name, path.stat().st_size)
