namespace Habit_tracker.Services;

public static class AppSettings
{
    const string RemindersKey = "reminders_enabled";
    const string HapticsKey = "haptics_enabled";

    public static bool RemindersEnabled
    {
        get => Preferences.Default.Get(RemindersKey, true);
        set => Preferences.Default.Set(RemindersKey, value);
    }

    public static bool HapticsEnabled
    {
        get => Preferences.Default.Get(HapticsKey, true);
        set => Preferences.Default.Set(HapticsKey, value);
    }

    public static void Tap()
    {
        if (!HapticsEnabled)
            return;

        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch
        {
            // Desktop builds have no vibrator.
        }
    }
}
