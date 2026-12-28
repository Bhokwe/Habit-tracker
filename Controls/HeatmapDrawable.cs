namespace Habit_tracker.Controls;

/// <summary>
/// GitHub-style 7×16 history grid. One draw call instead of a cell per day.
/// </summary>
public class HeatmapDrawable : IDrawable
{
    public const int Weeks = 16;
    public const int Days = 7;

    public int[] Levels { get; private set; } = new int[Weeks * Days];

    public event EventHandler? Changed;

    public void SetLevels(int[] levels)
    {
        Levels = levels.Length == Weeks * Days ? levels : new int[Weeks * Days];
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        const float gap = 3f;
        var cell = Math.Min(
            (dirtyRect.Width - gap * (Weeks - 1)) / Weeks,
            (dirtyRect.Height - gap * (Days - 1)) / Days);
        if (cell <= 0)
            return;

        var gridWidth = cell * Weeks + gap * (Weeks - 1);
        var gridHeight = cell * Days + gap * (Days - 1);
        var originX = dirtyRect.X + (dirtyRect.Width - gridWidth) / 2f;
        var originY = dirtyRect.Y + (dirtyRect.Height - gridHeight) / 2f;

        var empty = Application.Current?.RequestedTheme == AppTheme.Light
            ? Color.FromArgb("#E9E5F5")
            : Color.FromArgb("#242736");

        for (var week = 0; week < Weeks; week++)
        {
            for (var day = 0; day < Days; day++)
            {
                var level = Levels[week * Days + day];
                canvas.FillColor = level switch
                {
                    1 => Color.FromArgb("#4C1D95"),
                    2 => Color.FromArgb("#7C3AED"),
                    >= 3 => Color.FromArgb("#A855F7"),
                    _ => empty
                };

                var x = originX + week * (cell + gap);
                var y = originY + day * (cell + gap);
                canvas.FillRoundedRectangle(x, y, cell, cell, 2);
            }
        }
    }
}
