using Cybertrap.Screens.Floors3D;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class LabelPlacementTests
    {
        private static readonly Vector2[] Anchors = { new Vector2(100f, 100f), new Vector2(300f, 100f) };
        private static readonly Vector2 Size = new Vector2(80f, 20f);

        [Test]
        public void Under_CentresTheLabelBelowItsAnchor()
        {
            Assert.That(LabelPlacement.Under(Anchors[0], Size), Is.EqualTo(new Rect(60f, 100f, 80f, 20f)));
        }

        [Test]
        public void Choose_FirstAnchorFree_KeepsIt()
        {
            var chosen = LabelPlacement.Choose(Anchors, Size, new[] { new Rect(0f, 0f, 500f, 90f) });

            Assert.That(chosen, Is.EqualTo(Anchors[0]));
        }

        [Test]
        public void Choose_FirstAnchorCovered_TakesTheNext()
        {
            var chosen = LabelPlacement.Choose(Anchors, Size, new[] { new Rect(90f, 110f, 20f, 20f) });

            Assert.That(chosen, Is.EqualTo(Anchors[1]));
        }

        [Test]
        public void Choose_EveryAnchorCovered_FallsBackToTheFirst()
        {
            var chosen = LabelPlacement.Choose(Anchors, Size, new[] { new Rect(0f, 0f, 500f, 500f) });

            Assert.That(chosen, Is.EqualTo(Anchors[0]));
        }
    }
}
