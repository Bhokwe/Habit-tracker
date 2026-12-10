using CommunityToolkit.Mvvm.ComponentModel;

namespace Habit_tracker.Models;

public partial class WeekDayItem : ObservableObject
{
    public DateTime Date { get; init; }
    public string Label { get; init; } = "";
    public int DayNumber { get; init; }

    [ObservableProperty]
    bool isSelected;

    [ObservableProperty]
    bool hasCompletion;
}
