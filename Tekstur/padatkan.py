"""Memadatkan Langit_*.exr (dijalankan di dalam Blender, yang membawa OpenImageIO): blender -b -P Tekstur/padatkan.py"""
import glob, os
import OpenImageIO as oiio

AKAR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
for p in sorted(glob.glob(os.path.join(AKAR, "UnityProject", "Assets", "Resources", "HD", "Langit", "Langit_*.exr"))):
    b = oiio.ImageBuf(p)
    b.read(0, 0, True, oiio.HALF)
    b.specmod().attribute("compression", "dwaa:30")
    b.set_write_format(oiio.HALF)
    if not b.write(p + ".tmp.exr"):
        raise SystemExit(b.geterror())
    b.clear()
    os.replace(p + ".tmp.exr", p)
    print(os.path.basename(p), os.path.getsize(p) // 1024, "KB")
