using System.Windows.Input;
using Microsoft.Maui.Controls.Shapes;

namespace Habit_tracker.Controls;

/// <summary>
/// Round icon button. A transparent native Button on top swallows the tap so
/// parent gestures (like completing a habit card) don't fire as well.
/// </summary>
public class IconButton : Border
{
    public static readonly BindableProperty KindProperty =
        BindableProperty.Create(nameof(Kind), typeof(string), typeof(IconButton), null,
            propertyChanged: (b, _, n) => ((IconButton)b)._icon.Kind = (string?)n);

    public static readonly BindableProperty IconColorProperty =
        BindableProperty.Create(nameof(IconColor), typeof(Color), typeof(IconButton), Colors.White,
            propertyChanged: (b, _, n) => ((IconButton)b)._icon.Color = (Color)n);

    public static readonly BindableProperty IconSizeProperty =
        BindableProperty.Create(nameof(IconSize), typeof(double), typeof(IconButton), 18d,
            propertyChanged: (b, _, n) => ((IconButton)b)._icon.Size = (double)n);

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(IconButton), null,
            propertyChanged: (b, _, n) => ((IconButton)b)._button.Command = (ICommand?)n);

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(IconButton), null,
            propertyChanged: (b, _, n) => ((IconButton)b)._button.CommandParameter = n);

    readonly IconView _icon = new() { Size = 18 };
    readonly Button _button = new()
    {
        BackgroundColor = Colors.Transparent,
        BorderWidth = 0,
        Padding = 0,
        MinimumHeightRequest = 0,
        MinimumWidthRequest = 0,
        Text = string.Empty
    };

    public IconButton()
    {
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = 18 };
        WidthRequest = 36;
        HeightRequest = 36;
        Padding = 0;
        BackgroundColor = Colors.Transparent;
        Content = new Grid { Children = { _icon, _button } };
        _button.Clicked += async (_, _) => await Motion.PressAsync(this);
    }

    public string? Kind
    {
        get => (string?)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public Color IconColor
    {
        get => (Color)GetValue(IconColorProperty);
        set => SetValue(IconColorProperty, value);
    }

    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }
}
