using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Habit_tracker.Controls;
using Habit_tracker.Models;
using Habit_tracker.Services;

namespace Habit_tracker.ViewModels;

public partial class StatsViewModel : ObservableObject
{
    readonly DatabaseService _db = new();

    public HeatmapDrawable HeatmapDrawable { get; } = new();
    public ObservableCollection<HabitPerformanceItem> HabitPerformanceList { get; } = [];

    [ObservableProperty] double monthlyConsistencyPercent;
    [ObservableProperty] string monthlyConsistencyText = "0%";
    [ObservableProperty] int currentOverallStreak;
    [ObservableProperty] int bestOverallStreak;
    [ObservableProperty] double performanceListHeight = 72;

    public async Task LoadStatsAsync()
    {
        var today = DateTime.Today;
        var habits = await _db.GetHabitsAsync();
        var logs = await _db.GetLogsSinceAsync(today.AddDays(-160));

        var monthStart = today.AddDays(-29);
        var monthLogs = logs.Where(l => l.CompletedDate.Date >= monthStart && l.CompletedDate.Date <= today).ToList();
        var possible = habits.Count * 30;
        MonthlyConsistencyPercent = possible == 0
            ? 0
            : Math.Clamp(monthLogs.Count / (double)possible, 0, 1);
        MonthlyConsistencyText = $"{(int)Math.Round(MonthlyConsistencyPercent * 100)}%";

        var activeDays = logs
            .Select(l => l.CompletedDate.Date)
            .Where(d => d <= today)
            .ToHashSet();

        CurrentOverallStreak = activeDays.Contains(today)
            ? CountRun(activeDays, today)
            : CountRun(activeDays, today.AddDays(-1));
        BestOverallStreak = LongestRun(activeDays, today);

        HeatmapDrawable.SetLevels(BuildHeatmap(today, habits.Count, logs));

        HabitPerformanceList.Clear();
        foreach (var habit in habits.OrderBy(h => h.Title))
        {
            var done = monthLogs.Count(l => l.HabitId == habit.Id);
            if (string.IsNullOrWhiteSpace(habit.AccentColor))
                habit.ApplyDifficulty(habit.Difficulty);

            HabitPerformanceList.Add(new HabitPerformanceItem
            {
                Title = habit.Title,
                AccentColor = string.IsNullOrWhiteSpace(habit.AccentColor) ? "#7C3AED" : habit.AccentColor,
                CompletedLast30Days = done,
                Ratio = Math.Clamp(done / 30d, 0, 1)
            });
        }

        PerformanceListHeight = Math.Max(72, HabitPerformanceList.Count * 88);
    }

    [RelayCommand]
    async Task GoHome() => await Shell.Current.GoToAsync("//MainPage");

    [RelayCommand]
    async Task GoProfile() => await Shell.Current.GoToAsync("//ProfilePage");

    [RelayCommand]
    async Task GoRewards() => await Shell.Current.GoToAsync("//RewardsPage");

    static int[] BuildHeatmap(DateTime today, int habitCount, List<HabitLog> logs)
    {
        var thisSunday = today.AddDays(-(int)today.DayOfWeek);
        var start = thisSunday.AddDays(-7 * (HeatmapDrawable.Weeks - 1));
        var byDay = logs
            .GroupBy(l => l.CompletedDate.Date)
            .ToDictionary(g => g.Key, g => g.Select(l => l.HabitId).Distinct().Count());

        var levels = new int[HeatmapDrawable.Weeks * HeatmapDrawable.Days];
        for (var week = 0; week < HeatmapDrawable.Weeks; week++)
        {
            for (var day = 0; day < HeatmapDrawable.Days; day++)
            {
                var date = start.AddDays(week * 7 + day);
                if (date > today || habitCount == 0 || !byDay.TryGetValue(date, out var done) || done <= 0)
                {
                    levels[week * HeatmapDrawable.Days + day] = 0;
                    continue;
                }

                var ratio = done / (double)habitCount;
                levels[week * HeatmapDrawable.Days + day] = ratio >= 1 ? 3 : ratio >= 0.5 ? 2 : 1;
            }
        }

        return levels;
    }

    static int CountRun(HashSet<DateTime> days, DateTime from)
    {
        var count = 0;
        var cursor = from.Date;
        while (days.Contains(cursor))
        {
            count++;
            cursor = cursor.AddDays(-1);
        }

        return count;
    }

    static int LongestRun(HashSet<DateTime> days, DateTime today)
    {
        if (days.Count == 0)
            return 0;

        var best = 0;
        var run = 0;
        for (var date = days.Min(); date <= today; date = date.AddDays(1))
        {
            if (days.Contains(date))
            {
                run++;
                if (run > best)
                    best = run;
            }
            else
            {
                run = 0;
            }
        }

        return best;
    }
}
