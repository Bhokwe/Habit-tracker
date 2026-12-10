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
        await _viewModel.LoadProfileAsync();
    }
}
