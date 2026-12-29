"""Floor and wall kit (T043): floors, walls, curbs and glass partitions.

blender --background --factory-startup --python Art/Source/3D/architecture.py

Runs of modules go along x; a piece turned by 90 degrees goes along z. Pivot of each piece:
center of its base. Walls are detailed on both faces.

No outline on the architecture: on modules set side by side it draws a break every module.
Window panes are opaque (a see-through pane on an outer wall only shows the void behind it);
the glass material is kept for the partitions.
"""
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from piece import (COUNTER, DESK_TOP, EQUIPMENT, FLOOR, FLOOR_ALT, GLASS, WALL, Piece,  # noqa: E402
                   export_kit, material)

MODULE = 2.0
WALL_HEIGHT = 3.0
WALL_THICKNESS = 0.2
CURB_HEIGHT = 0.3
TRIM = 0.01  # how far plinths and caps stand out of the wall
PLINTH_HEIGHT = 0.12
CAP_HEIGHT = 0.04
SILL = 1.0
WINDOW = 1.4
FRAME = 0.06
PARTITION_HEIGHT = 2.6
PARTITION_THICKNESS = 0.05


def floor(name, cell):
    piece = Piece(name)
    piece.top_quad(1.0, 1.0, (0, 0, 0), cell)
    return piece


def trims(piece, length, height):
    """Dark plinth at the bottom and light cap on top, on both faces."""
    depth = WALL_THICKNESS + 2 * TRIM
    piece.box((length, PLINTH_HEIGHT, depth), (0, PLINTH_HEIGHT / 2, 0), COUNTER, outline=False)
    piece.box((length, CAP_HEIGHT, depth), (0, height - CAP_HEIGHT / 2, 0), DESK_TOP, outline=False)


def wall(name, length=MODULE, height=WALL_HEIGHT):
    piece = Piece(name)
    body = height - CAP_HEIGHT
    piece.box((length, body, WALL_THICKNESS), (0, body / 2, 0), WALL, outline=False)
    if height > 1.0:
        trims(piece, length, height)
    else:
        piece.box((length, CAP_HEIGHT, WALL_THICKNESS + 2 * TRIM), (0, height - CAP_HEIGHT / 2, 0), DESK_TOP, outline=False)
    return piece


def corner(name, height=WALL_HEIGHT):
    """Post closing the joint of two runs."""
    piece = Piece(name)
    body = height - CAP_HEIGHT
    piece.box((WALL_THICKNESS, body, WALL_THICKNESS), (0, body / 2, 0), WALL, outline=False)
    side = WALL_THICKNESS + 2 * TRIM
    if height > 1.0:
        piece.box((side, PLINTH_HEIGHT, side), (0, PLINTH_HEIGHT / 2, 0), COUNTER, outline=False)
    piece.box((side, CAP_HEIGHT, side), (0, height - CAP_HEIGHT / 2, 0), DESK_TOP, outline=False)
    return piece


def wall_window(name, width=WINDOW, sill=SILL, height=WINDOW):
    piece = Piece(name)
    top = sill + height
    lintel = WALL_HEIGHT - CAP_HEIGHT - top
    jamb = (MODULE - width) / 2
    piece.box((MODULE, sill, WALL_THICKNESS), (0, sill / 2, 0), WALL, outline=False)
    piece.box((MODULE, lintel, WALL_THICKNESS), (0, top + lintel / 2, 0), WALL, outline=False)
    for side in (-1, 1):
        piece.box((jamb, height, WALL_THICKNESS), (side * (MODULE - jamb) / 2, sill + height / 2, 0), WALL,
                  outline=False)
    depth = WALL_THICKNESS + 3 * TRIM
    for y in (sill + FRAME / 2, top - FRAME / 2):
        piece.box((width, FRAME, depth), (0, y, 0), COUNTER, outline=False)
    for x in (-(width - FRAME) / 2, (width - FRAME) / 2):
        piece.box((FRAME, height - 2 * FRAME, depth), (x, sill + height / 2, 0), COUNTER, outline=False)
    piece.box((0.05, height - 2 * FRAME, 0.05), (0, sill + height / 2, 0), COUNTER, outline=False)
    piece.box((width + 0.1, 0.05, WALL_THICKNESS + 0.08), (0, sill - 0.025, 0), DESK_TOP, outline=False)
    pane_width, pane_height = width - 2 * FRAME, height - 2 * FRAME
    piece.front_quad(pane_width, pane_height, (0, sill + height / 2, -0.015), GLASS)
    piece.back_quad(pane_width, pane_height, (0, sill + height / 2, 0.015), GLASS)
    trims(piece, MODULE, WALL_HEIGHT)
    return piece


def partition_door(name, height=PARTITION_HEIGHT):
    """Glazed module with a centered door leaf, fixed panes on both sides and above."""
    piece = Piece(name)
    depth, post, leaf, leaf_height = PARTITION_THICKNESS, 0.04, 1.0, 2.15
    for x in (-(MODULE - post) / 2, -(leaf + post) / 2, (leaf + post) / 2, (MODULE - post) / 2):
        piece.box((post, height, depth), (x, height / 2, 0), COUNTER, outline=False)
    piece.box((MODULE - 2 * post, 0.05, depth), (0, height - 0.025, 0), COUNTER, outline=False)
    piece.box((leaf, 0.05, depth), (0, leaf_height + 0.025, 0), COUNTER, outline=False)
    side = (MODULE - leaf) / 2 - 1.5 * post
    for sign in (-1, 1):
        x = sign * (leaf / 2 + post + side / 2)
        piece.box((side, 0.08, depth), (x, 0.04, 0), COUNTER, outline=False)
        for quad in (piece.front_quad, piece.back_quad):
            quad(side, height - 0.13, (x, 0.08 + (height - 0.13) / 2, 0), GLASS, slot=1)
    for quad in (piece.front_quad, piece.back_quad):
        quad(leaf, height - leaf_height - 0.1, (0, (leaf_height + height) / 2, 0), GLASS, slot=1)
    stile = 0.08
    for x in (-(leaf - stile) / 2, (leaf - stile) / 2):
        piece.box((stile, leaf_height, depth * 1.4), (x, leaf_height / 2, 0), EQUIPMENT, outline=False)
    piece.box((leaf - 2 * stile, 0.2, depth * 1.4), (0, 0.1, 0), EQUIPMENT, outline=False)
    piece.box((leaf - 2 * stile, stile, depth * 1.4), (0, leaf_height - stile / 2, 0), EQUIPMENT, outline=False)
    for quad in (piece.front_quad, piece.back_quad):
        quad(leaf - 2 * stile, leaf_height - stile - 0.2, (0, 0.2 + (leaf_height - stile - 0.2) / 2, 0), GLASS, slot=1)
    for z in (-0.07, 0.07):
        piece.box((0.035, 0.32, 0.03), (leaf / 2 - 0.14, 1.05, z), EQUIPMENT, outline=False)
    return piece


def partition(name, height):
    piece = Piece(name)
    post, bottom, top = 0.04, 0.08, 0.05
    for side in (-1, 1):
        piece.box((post, height, PARTITION_THICKNESS), (side * (MODULE - post) / 2, height / 2, 0), COUNTER,
                  outline=False)
    inner = MODULE - 2 * post
    piece.box((inner, bottom, PARTITION_THICKNESS), (0, bottom / 2, 0), COUNTER, outline=False)
    piece.box((inner, top, PARTITION_THICKNESS), (0, height - top / 2, 0), COUNTER, outline=False)
    glass = height - bottom - top
    piece.front_quad(inner, glass, (0, bottom + glass / 2, 0), GLASS, slot=1)
    piece.back_quad(inner, glass, (0, bottom + glass / 2, 0), GLASS, slot=1)
    return piece


def build():
    """Every piece of the kit. M_Glass is the second slot of the partitions."""
    palette, glass = material("M_Palette"), material("M_Glass")
    pieces = [
        floor("SM_Floor", FLOOR),
        floor("SM_Floor_Alt", FLOOR_ALT),
        wall("SM_Wall"),
        wall_window("SM_Wall_Window"),
        wall_window("SM_Wall_Bay", width=1.8, sill=0.8, height=1.7),
        corner("SM_Wall_Corner"),
        wall("SM_Curb", height=CURB_HEIGHT),
        corner("SM_Curb_Corner", height=CURB_HEIGHT),
        partition("SM_Partition_Glass", PARTITION_HEIGHT),
        partition_door("SM_Partition_Door"),
    ]
    return [piece.finish(*((palette, glass) if "Partition" in piece.name else (palette,)), drop_bottom=True)
            for piece in pieces]


if __name__ == "__main__":
    export_kit(build(), "Architecture")
