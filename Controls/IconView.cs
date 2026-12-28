using Microsoft.Maui.Controls.Shapes;
using MauiPath = Microsoft.Maui.Controls.Shapes.Path;

namespace Habit_tracker.Controls;

public class IconView : ContentView
{
    public static readonly BindableProperty KindProperty =
        BindableProperty.Create(nameof(Kind), typeof(string), typeof(IconView), null, propertyChanged: Refresh);

    public static readonly BindableProperty SizeProperty =
        BindableProperty.Create(nameof(Size), typeof(double), typeof(IconView), 20d, propertyChanged: Refresh);

    public static readonly BindableProperty ColorProperty =
        BindableProperty.Create(nameof(Color), typeof(Color), typeof(IconView), Colors.White, propertyChanged: Refresh);

    public static readonly BindableProperty FilledProperty =
        BindableProperty.Create(nameof(Filled), typeof(bool), typeof(IconView), false, propertyChanged: Refresh);

    public static readonly BindableProperty StrokeWidthProperty =
        BindableProperty.Create(nameof(StrokeWidth), typeof(double), typeof(IconView), 1.8, propertyChanged: Refresh);

    readonly MauiPath _path = new()
    {
        Aspect = Stretch.None,
        StrokeLineJoin = PenLineJoin.Round,
        StrokeLineCap = PenLineCap.Round,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center
    };

    public IconView()
    {
        InputTransparent = true;
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
        Content = _path;
        Update();
    }

    public string? Kind
    {
        get => (string?)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public double Size
    {
        get => (double)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public bool Filled
    {
        get => (bool)GetValue(FilledProperty);
        set => SetValue(FilledProperty, value);
    }

    public double StrokeWidth
    {
        get => (double)GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    static void Refresh(BindableObject bindable, object oldValue, object newValue) => ((IconView)bindable).Update();

    void Update()
    {
        var scale = Size / 24d;
        WidthRequest = Size;
        HeightRequest = Size;
        _path.WidthRequest = Size;
        _path.HeightRequest = Size;
        _path.Data = Icons.Create(Kind);
        _path.RenderTransform = new ScaleTransform(scale, scale);
        _path.StrokeThickness = StrokeWidth;

        var brush = new SolidColorBrush(Color ?? Colors.White);
        _path.Stroke = brush;
        _path.Fill = Filled ? brush : null;
    }
}
