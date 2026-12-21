using System;
using Cybertrap.Screens.NetworkMap.Navigation;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    public sealed class MapViewportTests
    {
        private const float Width = 40f;
        private const float Height = 20f;
        private const float WideAspect = 4f;
        private const float SquareAspect = 1f;
        private const float Margin = 0.1f;
        private const float MinRatio = 0.1f;
        private const float MaxRatio = 2f;
        private const float Step = 2f;
        private const float Tolerance = 1e-4f;

        private static MapViewport Viewport(float aspect = SquareAspect)
        {
            return new MapViewport(0f, -Height, Width, 0f, aspect, Margin, MinRatio, MaxRatio);
        }

        [Test]
        public void Fit_SquareScreen_ShowsTheWholeWidthWithMargin()
        {
            ViewState view = Viewport().Fit();

            Assert.That(view.CenterX, Is.EqualTo(Width / 2f));
            Assert.That(view.CenterY, Is.EqualTo(-Height / 2f));
            Assert.That(view.HalfHeight, Is.EqualTo(Width / 2f * (1f + Margin)).Within(Tolerance));
        }

        [Test]
        public void Fit_WideScreen_ShowsTheWholeHeightWithMargin()
        {
            Assert.That(Viewport(WideAspect).Fit().HalfHeight, Is.EqualTo(Height / 2f * (1f + Margin)).Within(Tolerance));
        }

        [Test]
        public void ZoomRatio_Fit_IsOne()
        {
            MapViewport viewport = Viewport();

            Assert.That(viewport.ZoomRatio(viewport.Fit()), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Zoom_In_KeepsTheAnchorAtTheSamePlaceOnScreen()
        {
            MapViewport viewport = Viewport();
            ViewState before = viewport.Fit();
            const float anchorX = 30f;
            const float anchorY = -5f;

            ViewState after = viewport.Zoom(before, Step, anchorX, anchorY);

            // The anchor is at the same fraction of the screen height from the centre, before and after.
            Assert.That((anchorX - after.CenterX) / after.HalfHeight,
                Is.EqualTo((anchorX - before.CenterX) / before.HalfHeight).Within(Tolerance));
            Assert.That((anchorY - after.CenterY) / after.HalfHeight,
                Is.EqualTo((anchorY - before.CenterY) / before.HalfHeight).Within(Tolerance));
            Assert.That(after.HalfHeight, Is.EqualTo(before.HalfHeight / Step).Within(Tolerance));
        }

        [Test]
        public void Zoom_PastTheLimits_StopsAtTheLimits()
        {
            MapViewport viewport = Viewport();
            ViewState view = viewport.Fit();
            const float hugeFactor = 1000f;

            Assert.That(viewport.Zoom(view, hugeFactor, 0f, 0f).HalfHeight, Is.EqualTo(viewport.MinHalfHeight));
            Assert.That(viewport.Zoom(view, 1f / hugeFactor, 0f, 0f).HalfHeight, Is.EqualTo(viewport.MaxHalfHeight));
        }

        [Test]
        public void Pan_OffTheMap_KeepsTheCentreOverTheMap()
        {
            MapViewport viewport = Viewport();
            const float farAway = 1000f;

            ViewState view = viewport.Pan(viewport.Fit(), farAway, -farAway);

            Assert.That(view.CenterX, Is.EqualTo(Width));
            Assert.That(view.CenterY, Is.EqualTo(-Height));
        }

        [Test]
        public void Constructor_NoAspect_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new MapViewport(0f, 0f, Width, Height, 0f, Margin, MinRatio, MaxRatio));
        }
    }
}
