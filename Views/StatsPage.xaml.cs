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
        await _viewModel.LoadStatsAsync();
    }
}
