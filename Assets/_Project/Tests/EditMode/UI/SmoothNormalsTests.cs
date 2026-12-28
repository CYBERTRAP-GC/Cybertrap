using Cybertrap.UI.Editor.Outline;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.UI
{
    public sealed class SmoothNormalsTests
    {
        private const float MaxMiter = 2f;
        private const float Tolerance = 1e-4f;

        [Test]
        public void Compute_HardEdgedBox_SharesOneDiagonalPerCorner()
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var mesh = box.GetComponent<MeshFilter>().sharedMesh;
            var vertices = mesh.vertices;

            var result = SmoothNormals.Compute(vertices, mesh.normals, mesh.triangles, MaxMiter);

            Object.DestroyImmediate(box);
            Assert.That(vertices.Length, Is.EqualTo(24));
            for (var i = 0; i < vertices.Length; i++)
            {
                var expected = vertices[i].normalized;
                Assert.That(Vector3.Distance(result[i], expected), Is.LessThan(Tolerance), $"vertex {i}");
                Assert.That(result[i].w, Is.EqualTo(Mathf.Sqrt(3f)).Within(Tolerance));
            }
        }

        [Test]
        public void Compute_FlatSheet_KeepsItsNormalWithoutMiter()
        {
            var vertices = new[] { Vector3.zero, Vector3.forward, Vector3.right };
            var normals = new[] { Vector3.up, Vector3.up, Vector3.up };

            var result = SmoothNormals.Compute(vertices, normals, new[] { 0, 1, 2 }, MaxMiter);

            Assert.That(result, Is.All.EqualTo(new Vector4(0f, 1f, 0f, 1f)));
        }

        [Test]
        public void Compute_SharpCorner_CapsTheMiter()
        {
            // Two faces folded almost flat onto each other: an uncapped miter would shoot far away.
            var folded = new Vector3(0f, -Mathf.Cos(0.2f), Mathf.Sin(0.2f));
            var vertices = new[] { Vector3.zero, Vector3.right, Vector3.forward, Vector3.zero, Vector3.right, Vector3.back };
            var normals = new[] { Vector3.up, Vector3.up, Vector3.up, folded, folded, folded };

            var result = SmoothNormals.Compute(vertices, normals, new[] { 0, 2, 1, 3, 4, 5 }, MaxMiter);

            Assert.That(result[0].w, Is.EqualTo(MaxMiter).Within(Tolerance));
        }

        [Test]
        public void Compute_VertexWithoutTriangle_KeepsItsOwnNormal()
        {
            var vertices = new[] { Vector3.zero, Vector3.forward, Vector3.right, Vector3.one };
            var normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.left };

            var result = SmoothNormals.Compute(vertices, normals, new[] { 0, 1, 2 }, MaxMiter);

            Assert.That(result[3], Is.EqualTo(new Vector4(-1f, 0f, 0f, 1f)));
        }
    }
}
