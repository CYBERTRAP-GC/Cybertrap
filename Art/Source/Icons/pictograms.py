"""Builds T_HostStatePictograms.png from the Lucide icons (ISC): one cell per host state, in the order
of the HostState enum. The picture holds masks only (red: glyph, alpha: disc); colors come from the
theme palette in the shader.

Run: python -I Art/Source/Icons/pictograms.py [<lucide folder> <output png>]   (needs numpy)
"""
import math
import os
import re
import struct
import sys
import xml.etree.ElementTree as ET
import zlib

import numpy as np

REPOSITORY = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
LUCIDE_FOLDER = os.path.join(REPOSITORY, "Assets", "ThirdParty", "Lucide", "Originals~")
ATLAS = os.path.join(REPOSITORY, "Assets", "_Art", "3D", "Kit", "States", "T_HostStatePictograms.png")

ICONS = ("check", "circle-question-mark", "bug", "lock", "ban")  # Healthy .. Isolated
CELL = 128
DISC_RADIUS = 0.45 * CELL  # the rest is padding against bleeding in the small mips
GLYPH_SHARE = 0.64  # glyph box over disc diameter
VIEWBOX = 24.0
STROKE = 2.5  # viewBox units, a bit thicker than Lucide's 2 to hold at 25 px on screen
CURVE_STEPS = 24

TOKENS = re.compile(r"[MmLlHhVvCcSsQqTtAaZz]|[-+]?(?:\d*\.\d+|\d+\.?)(?:[eE][-+]?\d+)?")


def cubic(p0, p1, p2, p3):
    for i in range(1, CURVE_STEPS + 1):
        t = i / CURVE_STEPS
        u = 1 - t
        yield tuple(u ** 3 * a + 3 * u * u * t * b + 3 * u * t * t * c + t ** 3 * d
                    for a, b, c, d in zip(p0, p1, p2, p3))


def arc(start, rx, ry, angle, large, sweep, end):
    """Endpoint to center conversion of the SVG specification (appendix B.2.4)."""
    if rx == 0 or ry == 0 or start == end:
        yield end
        return
    phi = math.radians(angle)
    cos, sin = math.cos(phi), math.sin(phi)
    dx, dy = (start[0] - end[0]) / 2, (start[1] - end[1]) / 2
    x, y = cos * dx + sin * dy, -sin * dx + cos * dy
    rx, ry = abs(rx), abs(ry)
    scale = math.sqrt(max(x * x / (rx * rx) + y * y / (ry * ry), 1.0))
    rx, ry = rx * scale, ry * scale
    over = rx * rx * y * y + ry * ry * x * x
    factor = math.sqrt(max(rx * rx * ry * ry - over, 0.0) / over) * (-1 if large == sweep else 1)
    cx, cy = factor * rx * y / ry, -factor * ry * x / rx
    center = (cos * cx - sin * cy + (start[0] + end[0]) / 2, sin * cx + cos * cy + (start[1] + end[1]) / 2)
    first = math.atan2((y - cy) / ry, (x - cx) / rx)
    delta = math.atan2((-y - cy) / ry, (-x - cx) / rx) - first
    if sweep and delta < 0:
        delta += 2 * math.pi
    if not sweep and delta > 0:
        delta -= 2 * math.pi
    for i in range(1, CURVE_STEPS + 1):
        a = first + delta * i / CURVE_STEPS
        px, py = rx * math.cos(a), ry * math.sin(a)
        yield (cos * px - sin * py + center[0], sin * px + cos * py + center[1])


def path_lines(data):
    """Polylines of an SVG path."""
    tokens = TOKENS.findall(data)
    lines, line, command, index = [], [], None, 0
    point, start, control = (0.0, 0.0), (0.0, 0.0), None

    def number():
        nonlocal index
        index += 1
        return float(tokens[index - 1])

    def pair(relative):
        x, y = number(), number()
        return (point[0] + x, point[1] + y) if relative else (x, y)

    while index < len(tokens):
        if tokens[index].isalpha():
            command = tokens[index]
            index += 1
        relative, kind = command.islower(), command.upper()
        previous, control = control, None
        if kind == "M":
            if len(line) > 1:
                lines.append(line)
            point = start = pair(relative)
            line = [point]
            command = "l" if relative else "L"
        elif kind == "Z":
            line.append(start)
            point = start
        elif kind in "LHV":
            if kind == "L":
                point = pair(relative)
            elif kind == "H":
                x = number()
                point = (point[0] + x if relative else x, point[1])
            else:
                y = number()
                point = (point[0], point[1] + y if relative else y)
            line.append(point)
        elif kind in "CS":
            if kind == "C":
                first = pair(relative)
            else:
                first = (2 * point[0] - previous[0], 2 * point[1] - previous[1]) if previous else point
            second, end = pair(relative), pair(relative)
            line.extend(cubic(point, first, second, end))
            point, control = end, second
        elif kind == "A":
            rx, ry, angle, large, sweep = number(), number(), number(), number(), number()
            end = pair(relative)
            line.extend(arc(point, rx, ry, angle, large, sweep, end))
            point = end
        else:
            raise ValueError(f"unsupported path command {command} in {data}")
    if len(line) > 1:
        lines.append(line)
    return lines


def icon_lines(path):
    lines = []
    for element in ET.parse(path).getroot():
        tag = element.tag.split("}")[-1]
        get = lambda name, default=0.0: float(element.get(name, default))  # noqa: E731
        if tag == "path":
            lines += path_lines(element.get("d"))
        elif tag == "circle":
            cx, cy, r = get("cx"), get("cy"), get("r")
            lines.append([(cx + r * math.cos(a), cy + r * math.sin(a))
                          for a in (2 * math.pi * i / 64 for i in range(65))])
        elif tag == "rect":
            x, y, w, h, r = get("x"), get("y"), get("width"), get("height"), get("rx")
            lines += path_lines(f"M{x + r} {y}H{x + w - r}A{r} {r} 0 0 1 {x + w} {y + r}V{y + h - r}"
                                f"A{r} {r} 0 0 1 {x + w - r} {y + h}H{x + r}A{r} {r} 0 0 1 {x} {y + h - r}"
                                f"V{y + r}A{r} {r} 0 0 1 {x + r} {y}Z")
        else:
            raise ValueError(f"unsupported element {tag} in {path}")
    return lines


def coverage(distance):
    return np.clip(0.5 - distance, 0.0, 1.0)


def cell_masks(lines):
    y, x = np.mgrid[0:CELL, 0:CELL] + 0.5
    disc = coverage(np.hypot(x - CELL / 2, y - CELL / 2) - DISC_RADIUS)
    scale = 2 * DISC_RADIUS * GLYPH_SHARE / VIEWBOX
    origin = CELL / 2 - VIEWBOX / 2 * scale
    nearest = np.full((CELL, CELL), np.inf)
    for line in lines:
        points = [(origin + px * scale, origin + py * scale) for px, py in line]
        for (ax, ay), (bx, by) in zip(points, points[1:]):
            dx, dy = bx - ax, by - ay
            length = dx * dx + dy * dy
            t = np.clip(((x - ax) * dx + (y - ay) * dy) / length, 0.0, 1.0) if length else 0.0
            nearest = np.minimum(nearest, np.hypot(x - ax - t * dx, y - ay - t * dy))
    return coverage(nearest - STROKE / 2 * scale), disc


def write_png(path, pixels):
    height, width, _ = pixels.shape
    raw = b"".join(b"\x00" + pixels[row].tobytes() for row in range(height))

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0))
                   + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))


def main(folder=LUCIDE_FOLDER, output=ATLAS):
    atlas = np.zeros((CELL, CELL * len(ICONS), 4), np.uint8)
    for column, name in enumerate(ICONS):
        glyph, disc = cell_masks(icon_lines(os.path.join(folder, name + ".svg")))
        cell = atlas[:, column * CELL:(column + 1) * CELL]
        cell[..., 0] = np.round(glyph * 255)
        cell[..., 3] = np.round(disc * 255)
    write_png(output, atlas)
    print(f"{output}: {len(ICONS)} cells of {CELL} px")


if __name__ == "__main__":
    main(*sys.argv[1:])
