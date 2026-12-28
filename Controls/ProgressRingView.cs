namespace Habit_tracker.Controls;

public class ProgressRingView : GraphicsView
{
    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(
            nameof(Progress),
            typeof(double),
            typeof(ProgressRingView),
            0d,
            propertyChanged: OnProgressChanged);

    public static readonly BindableProperty TrackColorProperty =
        BindableProperty.Create(
            nameof(TrackColor),
            typeof(Color),
            typeof(ProgressRingView),
            Color.FromArgb("#3B2A66"),
            propertyChanged: OnColorChanged);

    public static readonly BindableProperty ArcColorProperty =
        BindableProperty.Create(
            nameof(ArcColor),
            typeof(Color),
            typeof(ProgressRingView),
            Color.FromArgb("#E9D5FF"),
            propertyChanged: OnColorChanged);

    readonly RingDrawable _drawable = new();

    public ProgressRingView()
    {
        Drawable = _drawable;
        HeightRequest = 92;
        WidthRequest = 92;
        BackgroundColor = Colors.Transparent;
    }

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public Color TrackColor
    {
        get => (Color)GetValue(TrackColorProperty);
        set => SetValue(TrackColorProperty, value);
    }

    public Color ArcColor
    {
        get => (Color)GetValue(ArcColorProperty);
        set => SetValue(ArcColorProperty, value);
    }

    static void OnProgressChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not ProgressRingView view)
            return;

        var from = view._drawable.Progress;
        var to = (float)(double)newValue;
        view.AbortAnimation("RingProgress");
        new Animation(v =>
        {
            view._drawable.Progress = (float)v;
            view.Invalidate();
        }, from, to).Commit(view, "RingProgress", 16, 600, Easing.CubicOut);
    }

    static void OnColorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not ProgressRingView view)
            return;

        view._drawable.Track = view.TrackColor;
        view._drawable.Arc = view.ArcColor;
        view.Invalidate();
    }

    sealed class RingDrawable : IDrawable
    {
        public float Progress { get; set; }
        public Color Track { get; set; } = Color.FromArgb("#3B2A66");
        public Color Arc { get; set; } = Color.FromArgb("#E9D5FF");

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var stroke = 7f;
            canvas.StrokeSize = stroke;
            canvas.StrokeLineCap = LineCap.Round;

            var size = Math.Min(dirtyRect.Width, dirtyRect.Height) - stroke * 2;
            var x = (dirtyRect.Width - size) / 2;
            var y = (dirtyRect.Height - size) / 2;

            canvas.StrokeColor = Track;
            canvas.DrawEllipse(x, y, size, size);

            if (Progress <= 0)
                return;

            canvas.StrokeColor = Arc;
            var sweep = 360f * Math.Clamp(Progress, 0f, 1f);
            canvas.DrawArc(x, y, size, size, -90, -90 + sweep, true, false);
        }
    }
}
