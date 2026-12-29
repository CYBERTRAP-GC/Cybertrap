using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.UI.Editor.Outline
{
    /// <summary>
    /// Bakes the outline directions into the tangents of every model of the kit at import. The kit has no
    /// normal map, so the tangents are free and the single UV set stays untouched (ASSET_PIPELINE).
    /// </summary>
    public sealed class OutlinePostprocessor : AssetPostprocessor
    {
        private const string Folder = "Assets/_Art/3D/Kit/";
        private const float MaxMiter = 2f;

        public override uint GetVersion() => 1;

        private void OnPostprocessModel(GameObject model)
        {
            if (!assetPath.StartsWith(Folder))
            {
                return;
            }

            foreach (var filter in model.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = filter.sharedMesh;
                mesh.tangents = SmoothNormals.Compute(mesh.vertices, mesh.normals, mesh.triangles, MaxMiter);

                // The shader reads the red vertex color as "outline me": a mesh without colors is all outline.
                if (mesh.colors32.Length == 0)
                {
                    mesh.colors32 = Enumerable.Repeat(new Color32(255, 255, 255, 255), mesh.vertexCount).ToArray();
                }
            }
        }
    }
}
