using Habit_tracker.Controls;
using Habit_tracker.ViewModels;

namespace Habit_tracker.Views;

public partial class ProfilePage : ContentPage
{
    readonly ProfileViewModel _viewModel = new();

    public ProfilePage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _ = Motion.StaggerInAsync(PageBody);
        await _viewModel.LoadProfileAsync();
    }

    async void OnPop(object? sender, TappedEventArgs e)
    {
        if (sender is VisualElement view)
            await Motion.PopAsync(view);
    }
}
