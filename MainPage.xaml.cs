using System.ComponentModel;
using Habit_tracker.Controls;
using Habit_tracker.Services;
using Habit_tracker.ViewModels;

namespace Habit_tracker;

public partial class MainPage : ContentPage
{
    readonly MainViewModel _viewModel = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        QuickActions.Requested += OnQuickAction;
        _ = Motion.StaggerInAsync(PageBody, 60);
        await _viewModel.LoadAsync();
        OnQuickAction(this, EventArgs.Empty);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        QuickActions.Requested -= OnQuickAction;
    }

    void OnQuickAction(object? sender, EventArgs e)
    {
        if (QuickActions.TryConsume(QuickAction.NewHabit))
            _viewModel.OpenCreateQuestCommand.Execute(null);
    }

    async void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.ShowCreateQuest))
        {
            if (_viewModel.ShowCreateQuest)
                await Motion.ShowSheetAsync(QuestOverlay, QuestSheet);
            else if (QuestOverlay.IsVisible)
                await Motion.HideSheetAsync(QuestOverlay, QuestSheet);
        }
        else if (e.PropertyName == nameof(MainViewModel.ShowSearch) && _viewModel.ShowSearch)
        {
            SearchEntry.Opacity = 0;
            SearchEntry.TranslationY = -8;
            await Task.WhenAll(SearchEntry.FadeTo(1, 180), SearchEntry.TranslateTo(0, 0, 220, Easing.CubicOut));
            SearchEntry.Focus();
        }
    }

    async void OnPop(object? sender, TappedEventArgs e)
    {
        if (sender is VisualElement view)
            await Motion.PopAsync(view);
    }
}
