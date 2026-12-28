"""Floor tile of a desk (T058). Its color and the pictogram above it carry the host state.

blender --background --factory-startup --python Art/Source/3D/states.py

One face mapped on the healthy palette cell: the shader slides it to the cell of the state.
"""
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from piece import HEALTHY, Piece, export_kit, material  # noqa: E402

TILE_WIDTH, TILE_DEPTH = 2.0, 1.7


def build():
    tile = Piece("SM_StateTile")
    tile.top_quad(TILE_WIDTH, TILE_DEPTH, (0, 0, 0), HEALTHY)
    return [tile.finish(material("M_Palette"))]


if __name__ == "__main__":
    export_kit(build(), "States")
