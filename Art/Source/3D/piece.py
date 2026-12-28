"""What the 3D kit scripts share: building a piece on the palette and exporting it.

Sizes and positions are written in Unity coordinates (x right, y up, z forward, meters) and
converted to Blender once, so they match the Unity scene.
"""
import math
import os

import bmesh
import bpy
from mathutils import Matrix, Vector

REPOSITORY = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
KIT_FOLDER = os.path.join(REPOSITORY, "Assets", "_Art", "3D", "Kit")

# Size of T_Palette.png and of one of its cells, in pixels (PaletteLayout.cs).
PALETTE_WIDTH, PALETTE_HEIGHT, CELL_SIZE = 64, 16, 4

# Palette cells (column, row), same layout as PaletteLayout.cs.
ACCENT = (6, 0)
HEALTHY = (7, 0)
FLOOR = (0, 2)
FLOOR_ALT = (1, 2)
WALL = (2, 2)
GLASS = (3, 2)
DESK_TOP = (4, 2)
EQUIPMENT = (5, 2)
PLATFORM = (6, 2)
COUNTER = (9, 2)

# A face this flat on the ground is never seen (ASSET_PIPELINE: no hidden faces).
FLOOR_NORMAL_Z, FLOOR_HEIGHT = -0.99, 1e-5


def to_blender(v):
    return Vector((-v[0], -v[2], v[1]))


def cell_uv(cell):
    column, row = cell
    half = CELL_SIZE / 2
    return ((column * CELL_SIZE + half) / PALETTE_WIDTH, 1 - (row * CELL_SIZE + half) / PALETTE_HEIGHT)


def placement(center, pitch=0.0, yaw=0.0):
    return (Matrix.Translation(center)
            @ Matrix.Rotation(math.radians(yaw), 4, "Y")
            @ Matrix.Rotation(math.radians(pitch), 4, "X"))


def material(name):
    """An empty material: Unity does not import it, only the slot order matters."""
    return bpy.data.materials.get(name) or bpy.data.materials.new(name)


class Piece:
    """One mesh of the kit: parts are added one by one, each on a single palette cell."""

    def __init__(self, name):
        self.name = name
        self.bm = bmesh.new()
        self.bm.loops.layers.uv.new("UVMap")
        self.bm.faces.layers.int.new("no_outline")

    def _add(self, part, cell, transform, outline, slot=0):
        layer = part.loops.layers.uv.get("UVMap") or part.loops.layers.uv.new("UVMap")
        uv = cell_uv(cell)
        skip = part.faces.layers.int.new("no_outline")
        for face in part.faces:
            face[skip] = 0 if outline else 1
            face.material_index = slot
            for loop in face.loops:
                loop[layer].uv = uv
        bmesh.ops.transform(part, matrix=transform, verts=part.verts)
        for vert in part.verts:
            vert.co = to_blender(vert.co)
        bmesh.ops.reverse_faces(part, faces=part.faces)  # the conversion mirrors the mesh
        mesh = bpy.data.meshes.new("part")
        part.to_mesh(mesh)
        part.free()
        self.bm.from_mesh(mesh)
        bpy.data.meshes.remove(mesh)

    def box(self, size, center, cell, bevel=0.0, pitch=0.0, yaw=0.0, outline=True):
        part = bmesh.new()
        bmesh.ops.create_cube(part, size=1.0)
        bmesh.ops.scale(part, vec=size, verts=part.verts)
        if bevel > 0:
            bmesh.ops.bevel(part, geom=part.edges[:], offset=bevel, offset_type="OFFSET",
                            segments=1, profile=0.5, affect="EDGES", clamp_overlap=True)
        self._add(part, cell, placement(center, pitch, yaw), outline)

    def cylinder(self, radius, length, center, cell, sides=8, axis="y", yaw=0.0, outline=True):
        part = bmesh.new()
        bmesh.ops.create_cone(part, cap_ends=True, segments=sides,
                              radius1=radius, radius2=radius, depth=length)
        align = {
            "x": Matrix.Rotation(math.radians(90), 4, "Y"),
            "y": Matrix.Rotation(math.radians(90), 4, "X"),
            "z": Matrix.Identity(4),
        }[axis]
        self._add(part, cell, placement(center, 0.0, yaw) @ align, outline)

    def quad(self, corners, center, cell, slot=0, yaw=0.0):
        """A single face without outline; its normal follows the right hand rule on the corners."""
        part = bmesh.new()
        part.faces.new([part.verts.new(c) for c in corners])
        self._add(part, cell, placement(center, 0.0, yaw), False, slot)

    def front_quad(self, width, height, center, cell, slot=0, yaw=0.0):
        """A single face looking toward -z, the seated user (screen glass, pane)."""
        hw, hh = width / 2, height / 2
        self.quad([(-hw, -hh, 0), (-hw, hh, 0), (hw, hh, 0), (hw, -hh, 0)], center, cell, slot, yaw)

    def back_quad(self, width, height, center, cell, slot=0):
        """A single face looking toward +z."""
        hw, hh = width / 2, height / 2
        self.quad([(hw, -hh, 0), (hw, hh, 0), (-hw, hh, 0), (-hw, -hh, 0)], center, cell, slot)

    def top_quad(self, width, depth, center, cell):
        """A single face looking up (floor tile)."""
        hw, hd = width / 2, depth / 2
        self.quad([(-hw, 0, -hd), (-hw, 0, hd), (hw, 0, hd), (hw, 0, -hd)], center, cell)

    def finish(self, *materials, drop_bottom=False):
        self.bm.normal_update()
        if drop_bottom:
            hidden = [f for f in self.bm.faces
                      if f.normal.z < FLOOR_NORMAL_Z and all(abs(v.co.z) < FLOOR_HEIGHT for v in f.verts)]
            bmesh.ops.delete(self.bm, geom=hidden, context="FACES")
        bmesh.ops.triangulate(self.bm, faces=self.bm.faces[:])
        self.bm.normal_update()
        mesh = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for slot in materials:
            mesh.materials.append(slot)
        # Vertex color tells the engine where the outline goes: white drawn, black skipped.
        skip = mesh.attributes["no_outline"].data
        colors = mesh.color_attributes.new("Outline", "BYTE_COLOR", "CORNER").data
        for polygon in mesh.polygons:
            value = 0.0 if skip[polygon.index].value else 1.0
            for loop in polygon.loop_indices:
                colors[loop].color = (value, value, value, 1.0)
        return bpy.data.objects.new(self.name, mesh)


def export_fbx(obj, folder):
    bpy.context.scene.collection.objects.link(obj)
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(folder, obj.name + ".fbx"), use_selection=True, object_types={"MESH"},
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
        bake_space_transform=True, mesh_smooth_type="FACE", path_mode="STRIP")
    bpy.context.scene.collection.objects.unlink(obj)


def export_kit(pieces, name):
    """Writes one FBX per piece in the folder of the kit and prints the triangle counts."""
    folder = os.path.join(KIT_FOLDER, name)
    os.makedirs(folder, exist_ok=True)
    for piece in pieces:
        export_fbx(piece, folder)
        print("TRIANGLES", piece.name, len(piece.data.polygons))
