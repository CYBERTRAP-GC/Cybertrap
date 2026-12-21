using System.Collections.Generic;
using System.IO;
using Cybertrap.UI.Theme;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cybertrap.Sandbox.StyleTest.Editor
{
    /// <summary>
    /// The blockout meshes and the palette material. One unit box per palette cell, all its UVs on the
    /// cell center (ASSET_PIPELINE: every face maps onto the palette texture), kept as sub-assets of one file.
    /// </summary>
    public static class BlockoutAssets
    {
        private const string PaletteTexturePath = "Assets/_Art/3D/T_Palette.png";
        private const string LitShaderName = "Universal Render Pipeline/Lit";
        private const string OutlineShaderName = "Cybertrap/OutlineHull";
        private const string UnlitShaderName = "Universal Render Pipeline/Unlit";

        private static readonly Vector3[] FaceNormals =
        {
            Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
        };

        public static Material LoadOrCreateMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(StyleTestLayout.MaterialPath);
            if (material != null)
            {
                return material;
            }

            Directory.CreateDirectory(StyleTestLayout.BlockoutFolder);
            material = new Material(Shader.Find(LitShaderName)) { name = "M_Palette" };
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PaletteTexturePath));
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_SpecularHighlights", 0f);
            material.SetFloat("_EnvironmentReflections", 0f);
            AssetDatabase.CreateAsset(material, StyleTestLayout.MaterialPath);
            return material;
        }

        public static Material LoadOrCreateOutlineMaterial(Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(StyleTestLayout.OutlineMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find(OutlineShaderName)) { name = "M_Outline" };
                AssetDatabase.CreateAsset(material, StyleTestLayout.OutlineMaterialPath);
            }

            material.SetColor("_OutlineColor", color);
            material.SetFloat("_OutlineWidth", StyleTestLayout.OutlineWidth);
            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material LoadOrCreateShadowMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(StyleTestLayout.ShadowMaterialPath);
            if (material != null)
            {
                return material;
            }

            material = new Material(Shader.Find(UnlitShaderName)) { name = "M_ContactShadow" };
            material.SetTexture("_BaseMap", CreateShadowTexture());
            material.SetColor("_BaseColor", new Color(0f, 0f, 0f, StyleTestLayout.ShadowOpacity));
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.SetShaderPassEnabled("ShadowCaster", false);
            AssetDatabase.CreateAsset(material, StyleTestLayout.ShadowMaterialPath);
            return material;
        }

        /// <summary>A black square, full in the middle and soft toward the edge, alpha only.</summary>
        private static Texture2D CreateShadowTexture()
        {
            var size = StyleTestLayout.ShadowTextureSize;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            var half = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var distance = Mathf.Max(Mathf.Abs(x - half), Mathf.Abs(y - half)) / half;
                    var alpha = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(StyleTestLayout.ShadowPlateau, 1f, distance));
                    texture.SetPixel(x, y, new Color(0f, 0f, 0f, alpha));
                }
            }

            texture.Apply();
            File.WriteAllBytes(StyleTestLayout.ShadowTexturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(StyleTestLayout.ShadowTexturePath, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(StyleTestLayout.ShadowTexturePath);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(StyleTestLayout.ShadowTexturePath);
        }

        /// <summary>Returns the unit box of a palette cell, creating the mesh file and the sub-asset when missing.</summary>
        public static Mesh BoxForCell(int column, int row)
        {
            var name = "SM_Box_" + column + "_" + row;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(StyleTestLayout.MeshesPath))
            {
                if (asset is Mesh existing && existing.name == name)
                {
                    return existing;
                }
            }

            var mesh = CreateUnitBox(PaletteLayout.CellCenterUv(column, row));
            mesh.name = name;
            if (!File.Exists(StyleTestLayout.MeshesPath))
            {
                Directory.CreateDirectory(StyleTestLayout.BlockoutFolder);
                AssetDatabase.CreateAsset(mesh, StyleTestLayout.MeshesPath);
            }
            else
            {
                AssetDatabase.AddObjectToAsset(mesh, StyleTestLayout.MeshesPath);
            }

            return mesh;
        }

        private static Mesh CreateUnitBox(Vector2 uv)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            foreach (var normal in FaceNormals)
            {
                AddFace(normal, uv, vertices, normals, uvs, triangles);
            }

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddFace(
            Vector3 normal, Vector2 uv, List<Vector3> vertices, List<Vector3> normals, List<Vector2> uvs, List<int> triangles)
        {
            var tangent = Mathf.Abs(normal.y) > 0.5f ? Vector3.right : Vector3.up;
            var u = Vector3.Cross(normal, tangent).normalized;
            var v = Vector3.Cross(normal, u);
            var first = vertices.Count;
            var center = normal * 0.5f;
            vertices.Add(center - u * 0.5f - v * 0.5f);
            vertices.Add(center + u * 0.5f - v * 0.5f);
            vertices.Add(center + u * 0.5f + v * 0.5f);
            vertices.Add(center - u * 0.5f + v * 0.5f);
            for (var i = 0; i < 4; i++)
            {
                normals.Add(normal);
                uvs.Add(uv);
            }

            // Unity front faces are clockwise seen from outside: the cross product of the first two edges
            // points along the normal (checked against the built-in cube).
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
    }
}
