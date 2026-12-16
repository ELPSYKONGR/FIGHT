using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>
/// Fixed cold-steel Greatsword drawing specification in units of head diameter D.
/// Strictly zero weapon VFX (no glow, no bloom, no neon smear fan).
/// </summary>
internal static class GreatswordDrawing
{
    private const float POMMEL_TIP = -0.82f;
    private const float POMMEL_END = -0.66f;
    private const float GUARD_START = 0.36f;
    private const float GUARD_END = 0.48f;
    private const float BLADE_TAPER_START = 3.16f;
    private const float BLADE_TIP = 3.72f;

    private const float HILT_HALF_W = 0.058f;
    private const float POMMEL_HALF_W = 0.110f;
    private const float GUARD_HALF_W = 0.390f;
    private const float BLADE_ROOT_HALF_W = 0.180f;
    private const float BLADE_MID_HALF_W = 0.148f;

    private static readonly Color s_outline = new("242c38");
    private static readonly Color s_hiltWrap = new("353b46");
    private static readonly Color s_hiltBand = new("6c7686");
    private static readonly Color s_guardDark = new("4b5566");
    private static readonly Color s_guardLight = new("a8b5c8");
    private static readonly Color s_bladeLight = new("dce4ee");
    private static readonly Color s_bladeDark = new("7f8d9f");
    private static readonly Color s_fuller = new("4f5b6b");

    /// <summary>Draws a pure metallic greatsword aligned with grip and normalized axis, with zero weapon VFX.</summary>
    internal static void drawGreatsword(this CanvasItem canvas, Vector2 grip, Vector2 axis, float headDiameter)
    {
        var dir = axis.LengthSquared() > 1e-6f ? axis.Normalized() : Vector2.Up;
        var normal = new Vector2(-dir.Y, dir.X);

        // 1. Wide double-edged steel blade split along the central ridge for crisp metallic readability
        var lightSide = new[]
        {
            Pt(GUARD_END, 0f),
            Pt(GUARD_END, BLADE_ROOT_HALF_W),
            Pt(BLADE_TAPER_START, BLADE_MID_HALF_W),
            Pt(BLADE_TIP, 0f),
        };
        var darkSide = new[]
        {
            Pt(GUARD_END, 0f),
            Pt(BLADE_TIP, 0f),
            Pt(BLADE_TAPER_START, -BLADE_MID_HALF_W),
            Pt(GUARD_END, -BLADE_ROOT_HALF_W),
        };
        canvas.DrawColoredPolygon(lightSide, s_bladeLight);
        canvas.DrawColoredPolygon(darkSide, s_bladeDark);

        var bladeOutline = new[]
        {
            Pt(GUARD_END, BLADE_ROOT_HALF_W),
            Pt(BLADE_TAPER_START, BLADE_MID_HALF_W),
            Pt(BLADE_TIP, 0f),
            Pt(BLADE_TAPER_START, -BLADE_MID_HALF_W),
            Pt(GUARD_END, -BLADE_ROOT_HALF_W),
            Pt(GUARD_END, BLADE_ROOT_HALF_W),
        };
        canvas.DrawPolyline(bladeOutline, s_outline, 0.032f * headDiameter, true);
        canvas.DrawLine(Pt(GUARD_END + 0.08f, 0f), Pt(BLADE_TAPER_START - 0.15f, 0f), s_fuller, 0.036f * headDiameter, true);

        // 2. Two-handed wrapped hilt with metallic grip rings
        var hiltPoly = new[]
        {
            Pt(POMMEL_END, HILT_HALF_W),
            Pt(GUARD_START, HILT_HALF_W),
            Pt(GUARD_START, -HILT_HALF_W),
            Pt(POMMEL_END, -HILT_HALF_W),
        };
        canvas.DrawColoredPolygon(hiltPoly, s_hiltWrap);
        foreach (var ring in new[] { -0.44f, -0.18f, 0.10f })
        {
            canvas.DrawLine(Pt(ring, -HILT_HALF_W), Pt(ring, HILT_HALF_W), s_hiltBand, 0.035f * headDiameter, true);
        }

        // 3. Heavy steel crossguard
        var guardPoly = new[]
        {
            Pt(GUARD_START, GUARD_HALF_W),
            Pt(GUARD_END, GUARD_HALF_W * 0.88f),
            Pt(GUARD_END, -GUARD_HALF_W * 0.88f),
            Pt(GUARD_START, -GUARD_HALF_W),
        };
        canvas.DrawColoredPolygon(guardPoly, s_guardDark);
        canvas.DrawLine(Pt(GUARD_END - 0.02f, -GUARD_HALF_W * 0.84f), Pt(GUARD_END - 0.02f, GUARD_HALF_W * 0.84f),
            s_guardLight, 0.032f * headDiameter, true);
        canvas.DrawPolyline([.. guardPoly, guardPoly[0]], s_outline, 0.028f * headDiameter, true);

        // 4. Diamond counterweight pommel
        var pommelMid = (POMMEL_TIP + POMMEL_END) * 0.5f;
        var pommelPoly = new[]
        {
            Pt(POMMEL_TIP, 0f),
            Pt(pommelMid, POMMEL_HALF_W),
            Pt(POMMEL_END, HILT_HALF_W * 1.15f),
            Pt(POMMEL_END, -HILT_HALF_W * 1.15f),
            Pt(pommelMid, -POMMEL_HALF_W),
        };
        canvas.DrawColoredPolygon(pommelPoly, s_guardDark);
        canvas.DrawLine(Pt(POMMEL_TIP + 0.02f, 0f), Pt(pommelMid, POMMEL_HALF_W * 0.85f), s_guardLight, 0.026f * headDiameter, true);
        canvas.DrawPolyline([.. pommelPoly, pommelPoly[0]], s_outline, 0.026f * headDiameter, true);

        Vector2 Pt(float along, float across) =>
            grip + dir * (along * headDiameter) + normal * (across * headDiameter);
    }
}
