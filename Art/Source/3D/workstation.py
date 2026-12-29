"""Workstation kit (T057): desk, chair, tower, keyboard and one to three screens.

blender --background --factory-startup --python Art/Source/3D/workstation.py

The user sits on the -z side and looks toward +z. Pivot of each piece: center of its base.
The glass of the screens is on the second slot (M_Screen), unlit: it carries the host state.
Thin parts have no outline, they would turn into black blots.
"""
import math
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from piece import (ACCENT, COUNTER, DESK_TOP, EQUIPMENT, HEALTHY, PLATFORM, WALL, Piece,  # noqa: E402
                   export_kit, material)

PANEL_HEIGHT, PANEL_DEPTH, PANEL_Y = 0.33, 0.03, 0.30
BEZEL = 0.02


def desk(palette):
    piece = Piece("SM_Desk_A")
    piece.box((1.6, 0.05, 0.8), (0, 0.725, 0), DESK_TOP, bevel=0.022)
    piece.box((0.06, 0.70, 0.70), (0.74, 0.35, 0), COUNTER, bevel=0.016)
    piece.box((0.42, 0.70, 0.68), (-0.53, 0.35, 0), COUNTER, bevel=0.018)
    for height in (0.155, 0.37, 0.585):
        piece.box((0.36, 0.19, 0.016), (-0.53, height, -0.342), WALL, bevel=0.006, outline=False)
        piece.box((0.13, 0.026, 0.018), (-0.53, height + 0.04, -0.355), EQUIPMENT, outline=False)
    piece.box((1.04, 0.30, 0.03), (0.19, 0.52, 0.31), COUNTER)
    return piece.finish(palette)


def monitor_1(palette, screen):
    piece = Piece("SM_Monitor_1")
    piece.cylinder(0.115, 0.016, (0, 0.008, 0.03), EQUIPMENT, sides=12, outline=False)
    piece.box((0.05, 0.17, 0.026), (0, 0.095, 0.045), PLATFORM, pitch=-6, outline=False)
    piece.box((0.57, 0.37, 0.032), (0, 0.31, 0), EQUIPMENT, bevel=0.014)
    piece.front_quad(0.53, 0.30, (0, 0.325, -0.0175), HEALTHY, slot=1)
    piece.box((0.08, 0.012, 0.004), (0, 0.145, -0.017), COUNTER, outline=False)
    return piece.finish(palette, screen)


def keyboard(palette):
    piece = Piece("SM_Keyboard")
    piece.box((0.46, 0.022, 0.165), (0, 0.011, 0), EQUIPMENT, bevel=0.006, outline=False)
    for depth in (-0.048, -0.016, 0.016, 0.048):
        piece.box((0.42, 0.008, 0.024), (0, 0.025, depth), PLATFORM, outline=False)
    piece.box((0.065, 0.032, 0.105), (0.33, 0.016, 0), EQUIPMENT, bevel=0.015, outline=False)
    return piece.finish(palette)


def chair(palette):
    piece = Piece("SM_Chair")
    piece.box((0.46, 0.08, 0.44), (0, 0.465, 0.02), EQUIPMENT, bevel=0.032)
    piece.box((0.42, 0.40, 0.065), (0, 0.715, -0.235), EQUIPMENT, bevel=0.030, pitch=-8)
    piece.box((0.06, 0.20, 0.03), (0, 0.50, -0.205), PLATFORM, outline=False)
    for side in (-0.25, 0.25):
        piece.box((0.035, 0.17, 0.035), (side, 0.545, -0.02), PLATFORM, outline=False)
        piece.box((0.065, 0.038, 0.27), (side, 0.645, -0.01), EQUIPMENT, bevel=0.016)
    piece.cylinder(0.028, 0.34, (0, 0.265, 0), PLATFORM, sides=8, outline=False)
    piece.cylinder(0.048, 0.13, (0, 0.155, 0), EQUIPMENT, sides=8, outline=False)
    for branch in range(5):
        angle = math.radians(branch * 72 + 36)
        x, z = math.sin(angle), math.cos(angle)
        yaw = math.degrees(angle)
        piece.box((0.048, 0.036, 0.25), (x * 0.125, 0.078, z * 0.125), PLATFORM, yaw=yaw, outline=False)
        piece.cylinder(0.032, 0.04, (x * 0.235, 0.032, z * 0.235), EQUIPMENT,
                       sides=8, axis="x", yaw=yaw, outline=False)
    return piece.finish(palette)


def tower(palette):
    piece = Piece("SM_Tower")
    piece.box((0.20, 0.43, 0.45), (0, 0.235, 0), EQUIPMENT, bevel=0.022)
    for z in (-0.16, 0.16):
        piece.box((0.16, 0.02, 0.05), (0, 0.01, z), PLATFORM, outline=False)
    piece.box((0.15, 0.37, 0.008), (0, 0.235, -0.228), PLATFORM, outline=False)
    for height in (0.11, 0.145, 0.18):
        piece.box((0.11, 0.013, 0.004), (0, height, -0.233), EQUIPMENT, outline=False)
    piece.cylinder(0.02, 0.008, (0, 0.375, -0.235), ACCENT, sides=8, axis="z", outline=False)
    for height in (0.13, 0.17, 0.21, 0.25):
        piece.box((0.004, 0.015, 0.26), (-0.101, height, 0.02), PLATFORM, outline=False)
    return piece.finish(palette)


def panel(piece, x, width, yaw):
    """One screen: dark body, and the glass on the unlit screen material (slot 1)."""
    z = -0.5 * abs(x) * math.sin(math.radians(abs(yaw)))
    piece.box((width, PANEL_HEIGHT, PANEL_DEPTH), (x, PANEL_Y, z), EQUIPMENT, bevel=0.012, yaw=yaw)
    front = PANEL_DEPTH / 2 + 0.0015
    turn = math.radians(yaw)
    center = (x - math.sin(turn) * front, PANEL_Y + 0.008, z - math.cos(turn) * front)
    piece.front_quad(width - 2 * BEZEL, PANEL_HEIGHT - 3 * BEZEL, center, HEALTHY, slot=1, yaw=yaw)


def stand(piece, arm):
    piece.cylinder(0.12, 0.016, (0, 0.008, 0.07), EQUIPMENT, sides=12, outline=False)
    piece.box((0.05, 0.27, 0.026), (0, 0.145, 0.07), PLATFORM, outline=False)
    piece.box((arm, 0.035, 0.022), (0, PANEL_Y - 0.02, 0.05), COUNTER, outline=False)


def monitor_2(palette, screen):
    piece = Piece("SM_Monitor_2")
    stand(piece, 0.55)
    for side in (-1, 1):
        panel(piece, side * 0.275, 0.54, side * 10)
    return piece.finish(palette, screen)


def monitor_3(palette, screen):
    piece = Piece("SM_Monitor_3")
    stand(piece, 0.95)
    panel(piece, 0.0, 0.48, 0)
    for side in (-1, 1):
        panel(piece, side * 0.485, 0.47, side * 18)
    return piece.finish(palette, screen)


def build():
    palette, screen = material("M_Palette"), material("M_Screen")
    return [desk(palette), chair(palette), tower(palette), keyboard(palette),
            monitor_1(palette, screen), monitor_2(palette, screen), monitor_3(palette, screen)]


if __name__ == "__main__":
    export_kit(build(), "Workstation")
