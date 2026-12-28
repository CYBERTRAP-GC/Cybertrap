using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// A small line drawing, drawn in the text color of its style, until the team has its icon set
    /// (T040). Shapes are given on a unit square and stretched to the size the style sheet gives.
    /// </summary>
    public sealed class Pictogram : VisualElement
    {
        private const string ClassName = "pictogram";
        private const float LineWidthRatio = 0.09f;
        private const float PauseBarRatio = 0.18f;
        private const float FullTurn = 360f;
        private const float HalfTurn = 180f;

        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private const float ClockRadius = 0.43f;

        private static readonly Vector2[] Triangle =
        {
            new Vector2(0.5f, 0.08f), new Vector2(0.96f, 0.9f), new Vector2(0.04f, 0.9f),
        };

        private static readonly Vector2[] ArrowUp =
        {
            new Vector2(0.5f, 0.2f), new Vector2(0.95f, 0.8f), new Vector2(0.05f, 0.8f),
        };

        private static readonly Vector2[] ArrowDown =
        {
            new Vector2(0.05f, 0.2f), new Vector2(0.95f, 0.2f), new Vector2(0.5f, 0.8f),
        };

        private static readonly Vector2[] PlayHead =
        {
            new Vector2(0.15f, 0.08f), new Vector2(0.95f, 0.5f), new Vector2(0.15f, 0.92f),
        };

        private static readonly Vector2[] LockBody =
        {
            new Vector2(0.12f, 0.45f), new Vector2(0.88f, 0.45f), new Vector2(0.88f, 0.95f), new Vector2(0.12f, 0.95f),
        };

        private static readonly Dictionary<PictogramShape, System.Action<Painter2D, Vector2>> Painters =
            new Dictionary<PictogramShape, System.Action<Painter2D, Vector2>>
            {
                [PictogramShape.Warning] = DrawWarning,
                [PictogramShape.Clock] = DrawClock,
                [PictogramShape.ArrowUp] = (painter, size) => Fill(painter, size, ArrowUp),
                [PictogramShape.ArrowDown] = (painter, size) => Fill(painter, size, ArrowDown),
                [PictogramShape.Pause] = DrawPause,
                [PictogramShape.Play] = (painter, size) => Fill(painter, size, PlayHead),
                [PictogramShape.Lock] = DrawLock,
            };

        private PictogramShape _shape;

        public Pictogram(PictogramShape shape)
        {
            _shape = shape;
            AddToClassList(ClassName);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public PictogramShape Shape
        {
            get => _shape;
            set
            {
                if (_shape != value)
                {
                    _shape = value;
                    MarkDirtyRepaint();
                }
            }
        }

        private void Draw(MeshGenerationContext context)
        {
            Vector2 size = contentRect.size;
            if (size.x <= 0 || size.y <= 0 || !Painters.TryGetValue(_shape, out var paint))
            {
                return;
            }

            Painter2D painter = context.painter2D;
            painter.fillColor = resolvedStyle.color;
            painter.strokeColor = resolvedStyle.color;
            painter.lineWidth = size.x * LineWidthRatio;
            painter.lineJoin = LineJoin.Round;
            painter.lineCap = LineCap.Round;
            paint(painter, size);
        }

        private static void DrawWarning(Painter2D painter, Vector2 size)
        {
            Path(painter, size, Triangle);
            painter.Stroke();

            // The exclamation mark: a bar and a dot under it.
            Line(painter, size, new Vector2(0.5f, 0.4f), new Vector2(0.5f, 0.62f));
            Line(painter, size, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.76f));
        }

        private static void DrawClock(Painter2D painter, Vector2 size)
        {
            painter.BeginPath();
            painter.Arc(Vector2.Scale(Centre, size), ClockRadius * size.x, 0f, FullTurn);
            painter.Stroke();
            Line(painter, size, Centre, new Vector2(0.5f, 0.27f));
            Line(painter, size, Centre, new Vector2(0.68f, 0.62f));
        }

        private static void DrawPause(Painter2D painter, Vector2 size)
        {
            painter.lineWidth = size.x * PauseBarRatio;
            Line(painter, size, new Vector2(0.25f, 0.15f), new Vector2(0.25f, 0.85f));
            Line(painter, size, new Vector2(0.75f, 0.15f), new Vector2(0.75f, 0.85f));
        }

        private static void DrawLock(Painter2D painter, Vector2 size)
        {
            Fill(painter, size, LockBody);

            // The shackle: the upper half of a circle on two short legs.
            painter.BeginPath();
            painter.MoveTo(Vector2.Scale(new Vector2(0.28f, 0.45f), size));
            painter.LineTo(Vector2.Scale(new Vector2(0.28f, 0.3f), size));
            painter.Arc(Vector2.Scale(new Vector2(0.5f, 0.3f), size), 0.22f * size.x, HalfTurn, FullTurn);
            painter.LineTo(Vector2.Scale(new Vector2(0.72f, 0.45f), size));
            painter.Stroke();
        }

        private static void Fill(Painter2D painter, Vector2 size, Vector2[] points)
        {
            Path(painter, size, points);
            painter.Fill();
        }

        private static void Path(Painter2D painter, Vector2 size, Vector2[] points)
        {
            painter.BeginPath();
            painter.MoveTo(Vector2.Scale(points[0], size));
            for (int i = 1; i < points.Length; i++)
            {
                painter.LineTo(Vector2.Scale(points[i], size));
            }

            painter.ClosePath();
        }

        private static void Line(Painter2D painter, Vector2 size, Vector2 from, Vector2 to)
        {
            painter.BeginPath();
            painter.MoveTo(Vector2.Scale(from, size));
            painter.LineTo(Vector2.Scale(to, size));
            painter.Stroke();
        }
    }
}
