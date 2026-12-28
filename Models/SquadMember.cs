namespace Habit_tracker.Models;

public class SquadMember
{
    public string Name { get; init; } = "";
    public int Level { get; init; }
    public int StreakDays { get; init; }
    public string AvatarInitials { get; init; } = "";
    public string ActionLabel { get; init; } = "Cheer";
    public string ActionColor { get; init; } = "#3B82F6";
    public string LevelLine => $"Lv.{Level} · {StreakDays}-day streak";
}
