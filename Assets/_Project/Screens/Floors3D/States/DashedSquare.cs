using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// Flat dashed rectangle on the floor, centred on the origin. Every side starts and ends on a dash, so
    /// the corners stay closed whatever the size.
    /// A casing grows every dash on all sides: drawn dark under the white one, it reads on a light floor.
    /// </summary>
    public static class DashedSquare
    {
        private const int CornersPerDash = 4;

        public static Mesh Build(float width, float depth, float line, float dash, float gap, float casing = 0f)
        {
            var vertices = new List<Vector3>();
            var half = line / 2f;
            foreach (var (start, end) in Dashes(width, dash, gap))
            {
                var from = start - width / 2f - (start <= 0f ? half : 0f);
                var to = end - width / 2f + (end >= width ? half : 0f);
                AddQuad(vertices, from, to, -depth / 2f - half, -depth / 2f + half, casing);
                AddQuad(vertices, from, to, depth / 2f - half, depth / 2f + half, casing);
            }

            foreach (var (start, end) in Dashes(depth, dash, gap))
            {
                var from = start - depth / 2f - (start <= 0f ? half : 0f);
                var to = end - depth / 2f + (end >= depth ? half : 0f);
                AddQuad(vertices, -width / 2f - half, -width / 2f + half, from, to, casing);
                AddQuad(vertices, width / 2f - half, width / 2f + half, from, to, casing);
            }

            return ToMesh(vertices);
        }

        private static IEnumerable<(float, float)> Dashes(float length, float dash, float gap)
        {
            var count = Mathf.Max(2, Mathf.RoundToInt((length + gap) / (dash + gap)));
            var size = (length - (count - 1) * gap) / count;
            for (var i = 0; i < count; i++)
            {
                var start = i * (size + gap);
                yield return (start, i == count - 1 ? length : start + size);
            }
        }

        private static void AddQuad(List<Vector3> vertices, float left, float right, float near, float far,
            float grow)
        {
            left -= grow;
            right += grow;
            near -= grow;
            far += grow;
            vertices.Add(new Vector3(left, 0f, near));
            vertices.Add(new Vector3(left, 0f, far));
            vertices.Add(new Vector3(right, 0f, far));
            vertices.Add(new Vector3(right, 0f, near));
        }

        private static Mesh ToMesh(List<Vector3> vertices)
        {
            var triangles = new List<int>();
            for (var first = 0; first < vertices.Count; first += CornersPerDash)
            {
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }

            var mesh = new Mesh { name = "DashedSquare" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
