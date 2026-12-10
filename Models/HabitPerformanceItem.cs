namespace Habit_tracker.Models;

public class HabitPerformanceItem
{
    public string Title { get; init; } = "";
    public string AccentColor { get; init; } = "#7C3AED";
    public int CompletedLast30Days { get; init; }
    public double Ratio { get; init; }
    public string Summary => $"{CompletedLast30Days}/30 Days, {(int)Math.Round(Ratio * 100)}%";
}
