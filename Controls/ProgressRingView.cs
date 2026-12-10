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

    static void OnProgressChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not ProgressRingView view)
            return;

        view._drawable.Progress = (float)(double)newValue;
        view.Invalidate();
    }

    sealed class RingDrawable : IDrawable
    {
        public float Progress { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var stroke = 7f;
            canvas.StrokeSize = stroke;
            canvas.StrokeLineCap = LineCap.Round;

            var size = Math.Min(dirtyRect.Width, dirtyRect.Height) - stroke * 2;
            var x = (dirtyRect.Width - size) / 2;
            var y = (dirtyRect.Height - size) / 2;

            canvas.StrokeColor = Color.FromArgb("#3B2A66");
            canvas.DrawEllipse(x, y, size, size);

            if (Progress <= 0)
                return;

            canvas.StrokeColor = Color.FromArgb("#E9D5FF");
            var sweep = 360f * Math.Clamp(Progress, 0f, 1f);
            canvas.DrawArc(x, y, size, size, -90, -90 + sweep, true, false);
        }
    }
}
