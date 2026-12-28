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
    readonly ReminderService _reminders = new();
    bool _loadingSettings;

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
    [ObservableProperty] bool isAutoTheme;
    [ObservableProperty] bool isLightTheme;
    [ObservableProperty] bool isDarkTheme;
    [ObservableProperty] string themeSummary = "";
    [ObservableProperty] bool remindersEnabled;
    [ObservableProperty] bool hapticsEnabled;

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
        Achievements.Add(Badge("First Step", "Complete at least one quest", "flag", "#3B82F6", logs.Count >= 1, "+10 XP"));
        Achievements.Add(Badge("Consistency Master", "Hold a 7-day streak", "bolt", "#F59E0B", bestHabitStreak >= 7, "+25 XP"));
        Achievements.Add(Badge("XP Grinder", "Reach level 3", "sparkle", "#A855F7", CurrentLevel >= 3, "+40 XP"));
        Achievements.Add(Badge("Habit Architect", "Keep 3 active quests", "layers", "#EC4899", habits.Count >= 3, "+30 XP"));

        LoadSettings();
    }

    // ── Settings ────────────────────────────────────────────

    public string VersionLabel => $"Version {AppInfo.Current.VersionString} (build {AppInfo.Current.BuildString})";

    void LoadSettings()
    {
        _loadingSettings = true;
        RemindersEnabled = AppSettings.RemindersEnabled;
        HapticsEnabled = AppSettings.HapticsEnabled;
        _loadingSettings = false;
        RefreshTheme();
    }

    [RelayCommand]
    void SetTheme(string mode)
    {
        if (!Enum.TryParse(mode, out ThemeMode themeMode))
            return;

        ThemeService.SetMode(themeMode);
        RefreshTheme();
    }

    async partial void OnRemindersEnabledChanged(bool value)
    {
        if (_loadingSettings)
            return;

        AppSettings.RemindersEnabled = value;
        var habits = await _db.GetHabitsAsync();
        if (value)
            await _reminders.RescheduleAllAsync(habits);
        else
            _reminders.CancelAll(habits);
    }

    partial void OnHapticsEnabledChanged(bool value)
    {
        if (_loadingSettings)
            return;

        AppSettings.HapticsEnabled = value;
        AppSettings.Tap();
    }

    [RelayCommand]
    async Task ResetProgress()
    {
        var confirm = await Shell.Current.DisplayAlert(
            "Reset everything?",
            "This deletes every quest, category, reward and all of your XP history. It can't be undone.",
            "Delete all",
            "Keep my data");
        if (!confirm)
            return;

        var habits = await _db.GetHabitsAsync();
        _reminders.CancelAll(habits);
        await _db.ResetAllAsync();

        await Shell.Current.DisplayAlert("Fresh start", "All progress has been cleared.", "OK");
        await LoadProfileAsync();
    }

    void RefreshTheme()
    {
        var mode = ThemeService.CurrentMode;
        IsAutoTheme = mode == ThemeMode.Auto;
        IsLightTheme = mode == ThemeMode.Light;
        IsDarkTheme = mode == ThemeMode.Dark;
        ThemeSummary = mode switch
        {
            ThemeMode.Light => "Always light.",
            ThemeMode.Dark => "Always dark.",
            _ => "Follows your device. When your phone or PC switches between light and dark, the app switches with it."
        };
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

        AppSettings.Tap();

        await Shell.Current.DisplayAlert(
            "Accountability",
            $"You sent a {friend.ActionLabel} to {friend.Name}!",
            "OK");
    }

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
