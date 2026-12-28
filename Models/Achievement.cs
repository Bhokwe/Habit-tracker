namespace Habit_tracker.Models;

public class Achievement
{
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public string Icon { get; init; } = "medal";
    public string BadgeColor { get; init; } = "#7C3AED";
    public bool IsUnlocked { get; init; }
    public string XpBonusText { get; init; } = "";
    public double Opacity => IsUnlocked ? 1 : 0.35;
}
