using System.ComponentModel;
using Habit_tracker.Controls;
using Habit_tracker.Services;
using Habit_tracker.ViewModels;

namespace Habit_tracker;

public partial class RewardsPage : ContentPage
{
    readonly RewardsViewModel _viewModel = new();

    public RewardsPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        QuickActions.Requested += OnQuickAction;
        await _viewModel.LoadAsync();
        _ = Motion.StaggerInAsync(PageBody);
        OnQuickAction(this, EventArgs.Empty);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        QuickActions.Requested -= OnQuickAction;
    }

    void OnQuickAction(object? sender, EventArgs e)
    {
        if (QuickActions.TryConsume(QuickAction.NewReward))
            _viewModel.OpenAddRewardCommand.Execute(null);
    }

    async void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(RewardsViewModel.ShowAddReward))
            return;

        if (_viewModel.ShowAddReward)
            await Motion.ShowSheetAsync(RewardOverlay, RewardSheet);
        else if (RewardOverlay.IsVisible)
            await Motion.HideSheetAsync(RewardOverlay, RewardSheet);
    }
}
