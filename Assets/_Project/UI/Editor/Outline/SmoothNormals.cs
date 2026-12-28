using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.UI.Editor.Outline
{
    /// <summary>
    /// The directions an outline grows along (sheet A-25). Hard edged models split their vertices: growing each
    /// along its own normal would open the outline at every corner, so vertices at one position share a direction.
    /// </summary>
    public static class SmoothNormals
    {
        private const float WeldPerMeter = 10000f;

        /// <summary>
        /// One entry per vertex. xyz: shared direction. w: miter, how much further a corner goes so that
        /// the faces around it keep the width, never more than <paramref name="maxMiter"/>.
        /// </summary>
        public static Vector4[] Compute(Vector3[] vertices, Vector3[] normals, int[] triangles, float maxMiter)
        {
            var sums = new Dictionary<Vector3Int, Vector3>();
            var faces = new Dictionary<Vector3Int, List<Vector3>>();
            for (var i = 0; i < triangles.Length; i += 3)
            {
                for (var corner = 0; corner < 3; corner++)
                {
                    var at = triangles[i + corner];
                    var here = vertices[at];
                    var angle = Vector3.Angle(
                        vertices[triangles[i + (corner + 1) % 3]] - here,
                        vertices[triangles[i + (corner + 2) % 3]] - here);
                    var key = Weld(here);
                    sums.TryGetValue(key, out var sum);
                    sums[key] = sum + normals[at] * angle;
                    if (!faces.TryGetValue(key, out var around))
                    {
                        faces[key] = around = new List<Vector3>();
                    }

                    around.Add(normals[at]);
                }
            }

            var result = new Vector4[vertices.Length];
            for (var i = 0; i < vertices.Length; i++)
            {
                result[i] = Direction(Weld(vertices[i]), normals[i], sums, faces, maxMiter);
            }

            return result;
        }

        private static Vector4 Direction(Vector3Int key, Vector3 own, Dictionary<Vector3Int, Vector3> sums,
            Dictionary<Vector3Int, List<Vector3>> faces, float maxMiter)
        {
            // A vertex no triangle uses, or faces that cancel out (two sided sheet), keeps its own normal.
            if (!sums.TryGetValue(key, out var sum) || sum.sqrMagnitude < Vector3.kEpsilon)
            {
                return new Vector4(own.x, own.y, own.z, 1f);
            }

            var shared = sum.normalized;
            var closest = 1f;
            foreach (var face in faces[key])
            {
                closest = Mathf.Min(closest, Vector3.Dot(shared, face));
            }

            return new Vector4(shared.x, shared.y, shared.z, 1f / Mathf.Max(closest, 1f / maxMiter));
        }

        private static Vector3Int Weld(Vector3 position) => Vector3Int.RoundToInt(position * WeldPerMeter);
    }
}
