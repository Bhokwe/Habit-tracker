using Microsoft.Maui.Controls.Shapes;

namespace Habit_tracker.Controls;

/// <summary>
/// Shared outline icon set, drawn on a 24×24 grid so every icon matches the nav bar.
/// </summary>
public static class Icons
{
    static readonly Dictionary<string, (string Data, FillRule Fill)> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["home"] = ("M3 10.5 L12 3 L21 10.5 L21 21 L3 21 Z M10 21 L10 15 L14 15 L14 21 Z", FillRule.EvenOdd),
        ["stats"] = ("M3 13 L7 13 L7 21 L3 21 Z M10 4 L14 4 L14 21 L10 21 Z M17 9 L21 9 L21 21 L17 21 Z", FillRule.Nonzero),
        ["trophy"] = ("M7 3 L17 3 L17 9 A5 5 0 0 1 7 9 Z M7 5 L4 5 L4 7 A3.5 3.5 0 0 0 7.5 10.5 M17 5 L20 5 L20 7 A3.5 3.5 0 0 1 16.5 10.5 M11 14 L13 14 L13 18 L11 18 Z M8 18 L16 18 L16 21 L8 21 Z", FillRule.Nonzero),
        ["profile"] = ("M12 3 A4 4 0 1 1 12 11 A4 4 0 1 1 12 3 Z M4 21 A8 7 0 0 1 20 21 Z", FillRule.Nonzero),
        ["settings"] = (BuildGear(), FillRule.EvenOdd),
        ["plus"] = ("M12 5 L12 19 M5 12 L19 12", FillRule.Nonzero),
        ["search"] = ("M11 4 A7 7 0 1 1 11 18 A7 7 0 1 1 11 4 Z M16 16 L20.5 20.5", FillRule.Nonzero),
        ["bell"] = ("M6 16 L6 11 A6 6 0 0 1 18 11 L18 16 L20 18 L4 18 Z M10 20.5 A2 2 0 0 0 14 20.5", FillRule.Nonzero),
        ["pencil"] = ("M4 20 L4.8 16.2 L15.5 5.5 A2.1 2.1 0 0 1 18.5 8.5 L7.8 19.2 Z M14 7 L17 10", FillRule.Nonzero),
        ["check"] = ("M5 12.5 L10 17.5 L19 7.5", FillRule.Nonzero),
        ["close"] = ("M6 6 L18 18 M18 6 L6 18", FillRule.Nonzero),
        ["trash"] = ("M4 7 L20 7 M9 7 L9 4 L15 4 L15 7 M6 7 L7 20 L17 20 L18 7 M10 11 L10 16 M14 11 L14 16", FillRule.Nonzero),
        ["flame"] = ("M12 3 C12 7 17 9 17 14 A5 5 0 0 1 7 14 C7 11 9 10 9.5 8 C11 9.5 11 11 11 12 C12.5 10.5 12 6 12 3 Z", FillRule.Nonzero),
        ["gift"] = ("M4 9 L20 9 L20 12 L4 12 Z M5 12 L5 20 L19 20 L19 12 M12 9 L12 20 M12 9 C10 9 7 8 8 5.5 C9 4 11 6 12 9 C13 6 15 4 16 5.5 C17 8 14 9 12 9", FillRule.Nonzero),
        ["medal"] = ("M8 3 L10.5 9 M16 3 L13.5 9 M12 9 A5.5 5.5 0 1 1 12 20 A5.5 5.5 0 1 1 12 9 Z", FillRule.Nonzero),
        ["sun"] = ("M12 8 A4 4 0 1 1 12 16 A4 4 0 1 1 12 8 Z M12 2 L12 4 M12 20 L12 22 M2 12 L4 12 M20 12 L22 12 M4.9 4.9 L6.3 6.3 M17.7 17.7 L19.1 19.1 M4.9 19.1 L6.3 17.7 M17.7 6.3 L19.1 4.9", FillRule.Nonzero),
        ["moon"] = ("M20 14.5 A8 8 0 1 1 9.5 4 A6.5 6.5 0 0 0 20 14.5 Z", FillRule.Nonzero),
        ["auto"] = ("M12 3 A9 9 0 1 1 12 21 A9 9 0 1 1 12 3 Z M12 3 L12 21 M12 7 L16 7 M12 11 L18 11 M12 15 L17 15", FillRule.Nonzero),
        ["vibrate"] = ("M8 4 L16 4 L16 20 L8 20 Z M4 8 L4 16 M20 8 L20 16", FillRule.Nonzero),
        ["shield"] = ("M12 3 L19 6 L19 11 C19 16 15.5 19.5 12 21 C8.5 19.5 5 16 5 11 L5 6 Z", FillRule.Nonzero),
        ["info"] = ("M12 3 A9 9 0 1 1 12 21 A9 9 0 1 1 12 3 Z M12 11 L12 16 M12 8 L12 8.01", FillRule.Nonzero),
        ["sparkle"] = ("M12 3 L13.8 10.2 L21 12 L13.8 13.8 L12 21 L10.2 13.8 L3 12 L10.2 10.2 Z", FillRule.Nonzero),
        ["flag"] = ("M5 21 L5 4 M5 4 L17 4 L15 8 L17 12 L5 12", FillRule.Nonzero),
        ["bolt"] = ("M13 2 L4 14 L12 14 L11 22 L20 10 L12 10 Z", FillRule.Nonzero),
        ["layers"] = ("M12 3 L21 8 L12 13 L3 8 Z M3 12.5 L12 17.5 L21 12.5 M3 16.5 L12 21.5 L21 16.5", FillRule.Nonzero),
        ["target"] = ("M12 3 A9 9 0 1 1 12 21 A9 9 0 1 1 12 3 Z M12 8 A4 4 0 1 1 12 16 A4 4 0 1 1 12 8 Z", FillRule.EvenOdd),
        ["calendar"] = ("M4 6 L20 6 L20 20 L4 20 Z M4 10 L20 10 M8 3 L8 7 M16 3 L16 7", FillRule.Nonzero),
        ["users"] = ("M9 4 A3.5 3.5 0 1 1 9 11 A3.5 3.5 0 1 1 9 4 Z M2 20 A7 6 0 0 1 16 20 M16 4.5 A3 3 0 0 1 16 10.5 M18 14 A6 6 0 0 1 22 20", FillRule.Nonzero),
        ["chevron"] = ("M9 6 L15 12 L9 18", FillRule.Nonzero),
    };

    public static Geometry? Create(string? kind)
    {
        if (string.IsNullOrWhiteSpace(kind) || !Map.TryGetValue(kind, out var icon))
            return null;

        var geometry = (PathGeometry)new PathGeometryConverter().ConvertFromInvariantString(icon.Data)!;
        geometry.FillRule = icon.Fill;
        return geometry;
    }

    static string BuildGear()
    {
        const int teeth = 8;
        const double outer = 10, inner = 7.6, cx = 12, cy = 12;
        var parts = new List<string>();

        for (var i = 0; i < teeth; i++)
        {
            var a = i * 360.0 / teeth;
            parts.Add(Point(inner, a - 16));
            parts.Add(Point(outer, a - 9));
            parts.Add(Point(outer, a + 9));
            parts.Add(Point(inner, a + 16));
        }

        var outline = "M" + string.Join(" L", parts) + " Z";
        var hole = FormattableString.Invariant($"M{cx + 3} {cy} A3 3 0 1 0 {cx - 3} {cy} A3 3 0 1 0 {cx + 3} {cy} Z");
        return outline + " " + hole;

        static string Point(double r, double degrees)
        {
            var rad = degrees * Math.PI / 180;
            return FormattableString.Invariant($"{cx + r * Math.Cos(rad):0.##} {cy + r * Math.Sin(rad):0.##}");
        }
    }
}
