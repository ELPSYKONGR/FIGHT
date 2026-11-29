using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>Fixed red saber design, in units of the character's visible head diameter.</summary>
internal static class ReferenceSaberDrawing
{
    private const float HILT_LENGTH = 0.91f;
    private const float BLADE_LENGTH = 1.81f;
    private const float GRIP_FROM_POMMEL = 0.29f;
    private const float BLADE_START = HILT_LENGTH - GRIP_FROM_POMMEL;
    private const float BLADE_END = BLADE_START + BLADE_LENGTH;
    private const float CORE_WIDTH = 0.075f;
    private const float MAX_SWEEP = 92f;

    private static readonly Color s_core = Colors.White;
    private static readonly Color s_red = new("ff1b05");

    // Outside to inside: the paused reference has a strong red edge and a long, dim falloff.
    private static readonly (float Width, float Alpha)[] s_glow =
    [
        (0.66f, 0.050f), (0.60f, 0.035f), (0.52f, 0.050f), (0.46f, 0.075f),
        (0.40f, 0.090f), (0.34f, 0.125f), (0.29f, 0.200f), (0.245f, 0.230f),
        (0.21f, 0.300f), (0.172f, 0.420f), (0.145f, 0.670f), (0.12f, 0.850f),
    ];

    // Cumulative end of each segment, then width in head diameters.
    private static readonly (float End, float Width, Color Ink)[] s_hilt =
    [
        (0.08f, 0.104f, new("b8b7b4")),
        (0.45f, 0.088f, new("616b6e")),
        (0.70f, 0.083f, new("b6b3b0")),
        (0.96f, 0.104f, new("766e6b")),
        (1.00f, 0.093f, new("9e9793")),
    ];

    internal static void drawReferenceSaber(this CanvasItem canvas, Vector2 grip, Vector2 axis,
        float headDiameter, float sweepDegrees, float sweepVisibility)
    {
        var emitter = At(BLADE_START);
        var coreEnd = At(BLADE_END - CORE_WIDTH / 2);
        var sweep = Mathf.Clamp(sweepDegrees, -MAX_SWEEP, MAX_SWEEP);
        var intensity = sweepVisibility * Mathf.SmoothStep(6, 23, Mathf.Abs(sweep));
        if (intensity > 0)
        {
            drawSweep(canvas, grip, axis, headDiameter, Mathf.DegToRad(sweep), intensity);
        }

        drawBladeGlow(canvas, emitter, coreEnd, axis, headDiameter);
        canvas.DrawLine(emitter, coreEnd, s_core, CORE_WIDTH * headDiameter, true);
        canvas.DrawCircle(coreEnd, CORE_WIDTH * headDiameter / 2, s_core, true, -1, true);

        var start = 0f;
        foreach (var (end, width, ink) in s_hilt)
        {
            canvas.DrawLine(At(HILT_LENGTH * start - GRIP_FROM_POMMEL), At(HILT_LENGTH * end - GRIP_FROM_POMMEL),
                ink, width * headDiameter, true);
            start = end;
        }

        Vector2 At(float distance) => grip + axis * (distance * headDiameter);
    }

    private static void drawBladeGlow(CanvasItem canvas, Vector2 emitter, Vector2 coreEnd, Vector2 axis, float diameter)
    {
        const int CAP_STEPS = 12;
        const int CAP_POINTS = CAP_STEPS + 1;
        var capsule = new Vector2[2 * CAP_POINTS];
        foreach (var (width, alpha) in s_glow)
        {
            for (var i = 0; i < CAP_POINTS; ++i)
            {
                var angle = Mathf.Pi * (i / (float)CAP_STEPS - 0.5f);
                var radius = axis.Rotated(angle) * (width * diameter / 2);
                capsule[i] = coreEnd + radius;
                capsule[i + CAP_POINTS] = emitter - radius;
            }

            canvas.DrawColoredPolygon(capsule, new Color(s_red, alpha));
        }
    }

    /// <summary>Follow actual historical grip positions and blade axes, including hand translation.</summary>
    internal static void drawReferenceSaberTrail(this CanvasItem canvas,
        IReadOnlyList<(Vector2 Grip, Vector2 Axis)> history, float diameter)
    {
        if (history.Count < 2)
        {
            return;
        }
        const int TIME_STEPS = 6;
        const int RADIAL_STEPS = 10;
        var angles = new float[history.Count];
        var weights = new float[history.Count];
        angles[0] = history[0].Axis.Angle();
        for (var i = 0; i < history.Count; i++)
        {
            if (i > 0)
            {
                angles[i] = angles[i - 1] + Mathf.Wrap(history[i].Axis.Angle() - angles[i - 1], -Mathf.Pi, Mathf.Pi);
            }
            var previous = history[Math.Max(0, i - 1)];
            var next = history[Math.Min(history.Count - 1, i + 1)];
            var speed = (next.Grip + next.Axis * (BLADE_END * diameter))
                .DistanceTo(previous.Grip + previous.Axis * (BLADE_END * diameter)) / diameter;
            weights[i] = Mathf.SmoothStep(.05f, .5f, speed);
        }
        // Smooth grip and angle between source samples, then feather in time and
        // along the blade. No outlines on internal cells: they caused the hard facets.
        foreach (var glow in new[] { true, false })
        {
            for (var i = 0; i < history.Count - 1; i++)
            {
                for (var step = 0; step < TIME_STEPS; step++)
                {
                    for (var radial = 0; radial < RADIAL_STEPS; radial++)
                    {
                        var a = Vertex(i, step / (float)TIME_STEPS, radial / (float)RADIAL_STEPS, glow);
                        var b = Vertex(i, (step + 1f) / TIME_STEPS, radial / (float)RADIAL_STEPS, glow);
                        var c = Vertex(i, (step + 1f) / TIME_STEPS, (radial + 1f) / RADIAL_STEPS, glow);
                        var d = Vertex(i, step / (float)TIME_STEPS, (radial + 1f) / RADIAL_STEPS, glow);
                        Triangle(a, b, c);
                        Triangle(a, c, d);
                    }
                }
            }
        }

        (Vector2 Point, Color Ink) Vertex(int index, float time, float radius, bool glow)
        {
            var before = Math.Max(0, index - 1);
            var after = Math.Min(history.Count - 1, index + 2);
            var grip = history[index].Grip.CubicInterpolate(history[index + 1].Grip,
                history[before].Grip, history[after].Grip, time);
            var angle = Mathf.CubicInterpolate(angles[index], angles[index + 1], angles[before], angles[after], time);
            var ray = Vector2.FromAngle(angle);
            var distance = glow ? Mathf.Lerp(-.08f, 1.1f, radius) : radius;
            var point = grip + ray * ((BLADE_START + BLADE_LENGTH * distance) * diameter);
            var age = (index + time) / (history.Count - 1);
            var fade = age * age * Mathf.Lerp(weights[index], weights[index + 1], time);
            var feather = glow ? Mathf.Sin(Mathf.Pi * radius) :
                Mathf.SmoothStep(0, .18f, radius) * (1 - Mathf.SmoothStep(.7f, 1, radius));
            return (point, new Color(glow ? s_red : s_core, fade * feather * (glow ? .22f : .65f)));
        }

        void Triangle((Vector2 Point, Color Ink) a, (Vector2 Point, Color Ink) b, (Vector2 Point, Color Ink) c)
        {
            if (Mathf.Abs((b.Point - a.Point).Cross(c.Point - a.Point)) > .001f &&
                MathF.Max(a.Ink.A, MathF.Max(b.Ink.A, c.Ink.A)) > .001f)
            {
                canvas.DrawPrimitive([a.Point, b.Point, c.Point], [a.Ink, b.Ink, c.Ink], []);
            }
        }
    }

    private static void drawSweep(CanvasItem canvas, Vector2 grip, Vector2 axis, float diameter,
        float angle, float intensity)
    {
        const int STEPS = 24;
        var edge = new Vector2[2 * (STEPS + 1)];
        for (var i = 0; i <= STEPS; ++i)
        {
            var u = i / (float)STEPS;
            var ray = axis.Rotated(angle * u) * diameter;
            edge[i] = grip + ray * BLADE_END;
            edge[^(i + 1)] = grip + ray * (BLADE_START + 0.10f + 0.16f * u);
        }

        Vector2[] outline = [.. edge, edge[0]];
        canvas.DrawPolyline(outline, new Color(s_red, intensity * 0.07f), diameter * 0.34f, true);
        canvas.DrawPolyline(outline, new Color(s_red, intensity * 0.17f), diameter * 0.25f, true);
        canvas.DrawPolyline(outline, new Color(s_red, intensity * 0.32f), diameter * 0.15f, true);
        canvas.DrawPolyline(outline, new Color(s_red, intensity * 0.82f), diameter * 0.07f, true);
        canvas.DrawColoredPolygon(edge, new Color(s_core, intensity));
    }
}
