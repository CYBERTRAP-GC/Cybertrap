"""Server room kit (T071): rack (also the backup bay), ARIA rack, ARIA platform and network box.

blender --background --factory-startup --python Art/Source/3D/servers.py

Lights sit on the second slot (M_Screen), unlit. Pivot of each piece: center of its base.
Racks face -z.
"""
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from piece import ACCENT, EQUIPMENT, HEALTHY, PLATFORM, Piece, export_kit, material  # noqa: E402

RACK_WIDTH, RACK_HEIGHT, RACK_DEPTH = 0.6, 2.0, 1.0


def rack(name, aria=False):
    piece = Piece(name)
    front = -RACK_DEPTH / 2
    piece.box((RACK_WIDTH, RACK_HEIGHT - 0.06, RACK_DEPTH), (0, (RACK_HEIGHT - 0.06) / 2 + 0.06, 0),
              EQUIPMENT, bevel=0.025)
    piece.box((RACK_WIDTH - 0.08, 0.06, RACK_DEPTH - 0.08), (0, 0.03, 0), PLATFORM, outline=False)
    piece.box((RACK_WIDTH - 0.08, RACK_HEIGHT - 0.2, 0.012), (0, RACK_HEIGHT / 2 + 0.03, front - 0.004),
              PLATFORM, outline=False)
    # Four status bands, the light that carries the state.
    for height in (0.52, 0.92, 1.32, 1.72):
        piece.front_quad(RACK_WIDTH - 0.18, 0.075, (0, height, front - 0.012), HEALTHY, slot=1)
    for height in (0.30, 0.70, 1.10, 1.50):
        piece.box((RACK_WIDTH - 0.2, 0.03, 0.006), (0, height, front - 0.012), EQUIPMENT, outline=False)
    # Side grille: the side the isometric camera sees most.
    for height in (0.55, 0.8, 1.05, 1.3, 1.55):
        piece.box((0.006, 0.05, RACK_DEPTH - 0.3), (-RACK_WIDTH / 2 - 0.002, height, 0), PLATFORM, outline=False)
    if aria:
        piece.box((RACK_WIDTH + 0.02, 0.09, RACK_DEPTH + 0.02), (0, RACK_HEIGHT - 0.03, 0), ACCENT, bevel=0.012)
        piece.front_quad(0.05, RACK_HEIGHT - 0.3, (-RACK_WIDTH / 2 + 0.07, RACK_HEIGHT / 2 + 0.02, front - 0.016),
                         ACCENT, slot=1)
    return piece


def platform():
    piece = Piece("SM_Platform_Aria")
    width, height, depth, edge = 4.0, 0.15, 3.0, 0.08
    piece.box((width, height, depth), (0, height / 2, 0), PLATFORM, bevel=0.02)
    for z in (-(depth - edge) / 2, (depth - edge) / 2):
        piece.box((width - 0.06, 0.012, edge), (0, height + 0.004, z), ACCENT, outline=False)
    for x in (-(width - edge) / 2, (width - edge) / 2):
        piece.box((edge, 0.012, depth - 2 * edge), (x, height + 0.004, 0), ACCENT, outline=False)
    return piece


def network_box():
    piece = Piece("SM_NetworkBox")
    piece.box((0.45, 0.3, 0.1), (0, 0.15, 0), EQUIPMENT, bevel=0.015)
    for x in (-0.14, -0.07, 0.0, 0.07):
        piece.front_quad(0.035, 0.035, (x, 0.2, -0.052), HEALTHY, slot=1)
    piece.box((0.34, 0.04, 0.01), (0, 0.08, -0.052), PLATFORM, outline=False)
    return piece


def build():
    palette, screen = material("M_Palette"), material("M_Screen")
    lit = [rack("SM_Rack"), rack("SM_Rack_Aria", aria=True), network_box()]
    return [piece.finish(palette, screen, drop_bottom=True) for piece in lit] + [
        platform().finish(palette, drop_bottom=True)]


if __name__ == "__main__":
    export_kit(build(), "Servers")
