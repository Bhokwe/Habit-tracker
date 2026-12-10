using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Habit_tracker.Models;
using Habit_tracker.Services;

namespace Habit_tracker.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    const string NameKey = "hero_name";
    readonly DatabaseService _db = new();

    public ObservableCollection<Achievement> Achievements { get; } = [];
    public ObservableCollection<SquadMember> SquadMembers { get; } = [];

    [ObservableProperty] string userName = "Hero";
    [ObservableProperty] string initials = "H";
    [ObservableProperty] int currentLevel = 1;
    [ObservableProperty] int currentXp;
    [ObservableProperty] int nextLevelXp = 100;
    [ObservableProperty] double xpProgress;
    [ObservableProperty] int overallStreakDays;
    [ObservableProperty] bool isEditingName;

    public ProfileViewModel()
    {
        UserName = Preferences.Default.Get(NameKey, "Hero");
        RefreshInitials();
        SquadMembers.Add(new SquadMember
        {
            Name = "Sandra",
            Level = 6,
            StreakDays = 18,
            AvatarInitials = "SA",
            ActionLabel = "Cheer",
            ActionColor = "#3B82F6"
        });
        SquadMembers.Add(new SquadMember
        {
            Name = "David",
            Level = 3,
            StreakDays = 4,
            AvatarInitials = "DA",
            ActionLabel = "Nudge",
            ActionColor = "#EC4899"
        });
        SquadMembers.Add(new SquadMember
        {
            Name = "Amina",
            Level = 8,
            StreakDays = 21,
            AvatarInitials = "AM",
            ActionLabel = "Cheer",
            ActionColor = "#3B82F6"
        });
    }

    public async Task LoadProfileAsync()
    {
        var today = DateTime.Today;
        var habits = await _db.GetHabitsAsync();
        foreach (var habit in habits)
        {
            if (string.IsNullOrWhiteSpace(habit.Difficulty))
                habit.ApplyDifficulty("Medium");
        }

        var logs = await _db.GetLogsSinceAsync(new DateTime(2000, 1, 1));
        CurrentXp = habits.Sum(h => logs.Count(l => l.HabitId == h.Id) * h.AwardXp);
        CurrentLevel = CurrentXp / 100 + 1;
        NextLevelXp = CurrentLevel * 100;
        var intoLevel = CurrentXp - (CurrentLevel - 1) * 100;
        XpProgress = intoLevel / 100d;

        var activeDays = logs.Select(l => l.CompletedDate.Date).Where(d => d <= today).ToHashSet();
        OverallStreakDays = activeDays.Contains(today)
            ? CountRun(activeDays, today)
            : CountRun(activeDays, today.AddDays(-1));

        var bestHabitStreak = habits.Count == 0 ? 0 : habits.Max(h => h.StreakCount);
        Achievements.Clear();
        Achievements.Add(Badge("First Step", "Complete at least one quest", "👣", "#3B82F6", logs.Count >= 1, "+10 XP"));
        Achievements.Add(Badge("Consistency Master", "Hold a 7-day streak", "⚡", "#F59E0B", bestHabitStreak >= 7, "+25 XP"));
        Achievements.Add(Badge("XP Grinder", "Reach level 3", "✨", "#7C3AED", CurrentLevel >= 3, "+40 XP"));
        Achievements.Add(Badge("Habit Architect", "Keep 3 active quests", "🏗️", "#EC4899", habits.Count >= 3, "+30 XP"));
    }

    [RelayCommand]
    async Task EditProfileNameAsync()
    {
        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            IsEditingName = true;
            return;
        }

        var input = await Shell.Current.DisplayPromptAsync(
            "Hero name",
            "What should we call you?",
            "Save",
            "Cancel",
            UserName,
            maxLength: 24);

        if (string.IsNullOrWhiteSpace(input))
            return;

        ApplyName(input);
    }

    [RelayCommand]
    void SaveProfileName()
    {
        ApplyName(string.IsNullOrWhiteSpace(UserName) ? "Hero" : UserName);
        IsEditingName = false;
    }

    [RelayCommand]
    async Task InteractWithFriendAsync(SquadMember? friend)
    {
        if (friend == null)
            return;

        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch
        {
            // Desktop builds have no vibrator.
        }

        await Shell.Current.DisplayAlert(
            "Accountability",
            $"You sent a {friend.ActionLabel} to {friend.Name}!",
            "OK");
    }

    [RelayCommand]
    async Task GoHome() => await Shell.Current.GoToAsync("//MainPage");

    [RelayCommand]
    async Task GoStats() => await Shell.Current.GoToAsync("//StatsPage");

    [RelayCommand]
    async Task GoLook() => await Shell.Current.GoToAsync("//SettingsPage");

    void ApplyName(string name)
    {
        UserName = name.Trim();
        Preferences.Default.Set(NameKey, UserName);
        RefreshInitials();
    }

    void RefreshInitials()
    {
        var parts = UserName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Initials = parts.Length switch
        {
            0 => "H",
            1 => parts[0][..1].ToUpperInvariant(),
            _ => $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}"
        };
    }

    static Achievement Badge(string title, string description, string icon, string color, bool unlocked, string bonus) =>
        new()
        {
            Title = title,
            Description = description,
            Icon = icon,
            BadgeColor = color,
            IsUnlocked = unlocked,
            XpBonusText = bonus
        };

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
}
