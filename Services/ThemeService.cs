namespace Habit_tracker.Services;

public enum ThemeMode
{
    Auto,
    Light,
    Dark
}

public static class ThemeService
{
    const string ModeKey = "theme_mode";

    static readonly Color Accent = Color.FromArgb("#7C3AED");
    static readonly Color AccentDark = Color.FromArgb("#9333EA");
    static readonly Color AccentSoft = Color.FromArgb("#2A2144");
    static readonly Color Streak = Color.FromArgb("#F59E0B");
    static readonly Color Success = Color.FromArgb("#A78BFA");

    public static ThemeMode CurrentMode { get; private set; } = ThemeMode.Auto;

    public static void Initialize()
    {
        Preferences.Default.Remove("color_palette");

        var saved = Preferences.Default.Get(ModeKey, nameof(ThemeMode.Auto));
        CurrentMode = Enum.TryParse(saved, out ThemeMode mode) ? mode : ThemeMode.Auto;
        Apply();
    }

    public static void SetMode(ThemeMode mode)
    {
        CurrentMode = mode;
        Preferences.Default.Set(ModeKey, mode.ToString());
        Apply();
    }

    public static void Apply()
    {
        if (Application.Current is null)
            return;

        // Unspecified lets the OS decide, so the app flips live when the device switches light/dark.
        Application.Current.UserAppTheme = CurrentMode switch
        {
            ThemeMode.Light => AppTheme.Light,
            ThemeMode.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };

        var resources = Application.Current.Resources;
        SetColor(resources, "Primary", Accent);
        SetColor(resources, "PrimaryDark", AccentDark);
        SetColor(resources, "Secondary", AccentSoft);
        SetColor(resources, "AccentSoft", AccentSoft);
        SetColor(resources, "StreakAccent", Streak);
        SetColor(resources, "Success", Success);
        SetColor(resources, "SuccessLight", AccentSoft);
        SetColor(resources, "SuccessDark", Success);

        if (resources.TryGetValue("PrimaryBrush", out var pb) && pb is SolidColorBrush primaryBrush)
            primaryBrush.Color = Accent;
        if (resources.TryGetValue("SecondaryBrush", out var sb) && sb is SolidColorBrush secondaryBrush)
            secondaryBrush.Color = AccentSoft;
    }

    static void SetColor(ResourceDictionary resources, string key, Color color)
    {
        if (resources.ContainsKey(key))
            resources[key] = color;
        else
            resources.Add(key, color);
    }
}
