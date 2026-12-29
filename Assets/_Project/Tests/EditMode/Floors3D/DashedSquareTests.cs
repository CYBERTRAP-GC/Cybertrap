using Cybertrap.Screens.Floors3D;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class DashedSquareTests
    {
        private const float Tolerance = 1e-4f;

        [TestCase(2.2f, 1.9f)]
        [TestCase(5f, 0.9f)]
        public void Build_AnySize_ClosesTheCorners(float width, float depth)
        {
            var mesh = DashedSquare.Build(width, depth, 0.07f, 0.24f, 0.16f);

            Assert.That(mesh.bounds.size.x, Is.EqualTo(width + 0.07f).Within(Tolerance));
            Assert.That(mesh.bounds.size.z, Is.EqualTo(depth + 0.07f).Within(Tolerance));
            Object.DestroyImmediate(mesh);
        }

        [Test]
        public void Build_Casing_GrowsEveryDashOnAllSides()
        {
            var mesh = DashedSquare.Build(2f, 2f, 0.07f, 0.24f, 0.16f, 0.02f);

            Assert.That(mesh.bounds.size.x, Is.EqualTo(2f + 0.07f + 0.04f).Within(Tolerance));
            Object.DestroyImmediate(mesh);
        }
    }
}
