using Habit_tracker.Controls;
using Habit_tracker.ViewModels;

namespace Habit_tracker.Views;

public partial class StatsPage : ContentPage
{
    readonly StatsViewModel _viewModel = new();

    public StatsPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
        _viewModel.HeatmapDrawable.Changed += (_, _) => HistoryHeatmap.Invalidate();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Application.Current is not null)
            Application.Current.RequestedThemeChanged += OnThemeChanged;
        HistoryHeatmap.Invalidate();
        _ = Motion.StaggerInAsync(PageBody);
        await _viewModel.LoadStatsAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Application.Current is not null)
            Application.Current.RequestedThemeChanged -= OnThemeChanged;
    }

    void OnThemeChanged(object? sender, AppThemeChangedEventArgs e) => HistoryHeatmap.Invalidate();
}
