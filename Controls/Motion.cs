namespace Habit_tracker.Controls;

/// <summary>Small, consistent animations shared by every screen.</summary>
public static class Motion
{
    public static async Task PressAsync(VisualElement view)
    {
        view.AbortAnimation("ScaleTo");
        await view.ScaleTo(0.9, 70, Easing.CubicOut);
        await view.ScaleTo(1, 140, Easing.SpringOut);
    }

    public static Task PopAsync(VisualElement view) => PressAsync(view);

    /// <summary>Fades and lifts each child in, one after another.</summary>
    public static async Task StaggerInAsync(Layout layout, int stepMs = 45)
    {
        var children = layout.Children.OfType<VisualElement>().Where(c => c.IsVisible).ToList();
        foreach (var child in children)
        {
            child.Opacity = 0;
            child.TranslationY = 18;
        }

        await Task.WhenAll(children.Select(async (child, i) =>
        {
            await Task.Delay(i * stepMs);
            await Task.WhenAll(
                child.FadeTo(1, 240, Easing.CubicOut),
                child.TranslateTo(0, 0, 300, Easing.CubicOut));
        }));
    }

    public static async Task ShowSheetAsync(VisualElement overlay, VisualElement sheet)
    {
        overlay.Opacity = 0;
        overlay.IsVisible = true;
        sheet.TranslationY = 480;
        await Task.WhenAll(
            overlay.FadeTo(1, 180, Easing.CubicOut),
            sheet.TranslateTo(0, 0, 320, Easing.CubicOut));
    }

    public static async Task HideSheetAsync(VisualElement overlay, VisualElement sheet)
    {
        await Task.WhenAll(
            overlay.FadeTo(0, 180, Easing.CubicIn),
            sheet.TranslateTo(0, 480, 220, Easing.CubicIn));
        overlay.IsVisible = false;
    }
}
