namespace Habit_tracker.Services;

public enum QuickAction
{
    None,
    NewHabit,
    NewReward
}

/// <summary>
/// Hand-off from the nav bar's + menu to the page that should open its create sheet.
/// The pending value survives navigation; pages already on screen react to the event.
/// </summary>
public static class QuickActions
{
    public static QuickAction Pending { get; private set; }

    public static event EventHandler? Requested;

    public static void Request(QuickAction action)
    {
        Pending = action;
        Requested?.Invoke(null, EventArgs.Empty);
    }

    public static bool TryConsume(QuickAction action)
    {
        if (Pending != action)
            return false;

        Pending = QuickAction.None;
        return true;
    }
}
