using Habit_tracker.Services;
using Microsoft.Maui.Controls.Shapes;

namespace Habit_tracker.Controls;

/// <summary>
/// Floating pill tab bar with a raised + in the middle. Inactive tabs show an outline
/// icon; the active tab expands into a pill with a filled icon and its label.
/// </summary>
public class NavBar : ContentView
{
    sealed record Tab(string Key, string Label, string Route, string Icon);

    static readonly Tab[] LeftTabs =
    [
        new("Home", "Home", "//MainPage", "home"),
        new("Stats", "Stats", "//StatsPage", "stats")
    ];

    static readonly Tab[] RightTabs =
    [
        new("Rewards", "Rewards", "//RewardsPage", "trophy"),
        new("Profile", "Profile", "//ProfilePage", "profile")
    ];

    static readonly Color Purple = Color.FromArgb("#7C3AED");
    const double BarHeight = 64;
    const double PlusSize = 58;

    public static readonly BindableProperty ActiveTabProperty =
        BindableProperty.Create(nameof(ActiveTab), typeof(string), typeof(NavBar), "Home",
            propertyChanged: (b, _, _) => ((NavBar)b).Build());

    Border? _plus;
    Grid? _menuOverlay;

    public NavBar()
    {
        Build();
    }

    public string ActiveTab
    {
        get => (string)GetValue(ActiveTabProperty);
        set => SetValue(ActiveTabProperty, value);
    }

    void Build()
    {
        // Two equal halves around a fixed centre slot keep the + exactly in the middle,
        // no matter which side the wider active pill is on.
        var left = BuildHalf(LeftTabs);
        var right = BuildHalf(RightTabs);
        var tabs = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(new GridLength(PlusSize + 16)),
                new ColumnDefinition(GridLength.Star)
            },
            Children = { left, right }
        };
        Grid.SetColumn(right, 2);

        var bar = new Border
        {
            HeightRequest = BarHeight,
            VerticalOptions = LayoutOptions.End,
            Content = tabs
        };
        bar.SetDynamicResource(StyleProperty, "NavBar");

        _plus = BuildPlus();

        Content = new Grid
        {
            HeightRequest = BarHeight + PlusSize / 2 - 6,
            Children = { bar, _plus }
        };
    }

    Grid BuildHalf(Tab[] half)
    {
        var grid = new Grid();
        for (var i = 0; i < half.Length; i++)
        {
            var tab = half[i];
            var isActive = tab.Key == ActiveTab;
            grid.ColumnDefinitions.Add(new ColumnDefinition(isActive ? new GridLength(1.6, GridUnitType.Star) : GridLength.Star));
            var item = isActive ? BuildActive(tab) : BuildInactive(tab);
            Grid.SetColumn(item, i);
            grid.Children.Add(item);
        }
        return grid;
    }

    View BuildActive(Tab tab)
    {
        var icon = new IconView { Kind = tab.Icon, Size = 20, Filled = true, Color = Purple };

        var label = new Label
        {
            Text = tab.Label,
            FontSize = 13,
            FontAttributes = FontAttributes.Bold,
            VerticalOptions = LayoutOptions.Center,
            LineBreakMode = LineBreakMode.NoWrap
        };
        label.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#4C1D95"), Color.FromArgb("#14121F"));

        var pill = new Border
        {
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 22 },
            Padding = new Thickness(10, 8, 14, 8),
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Content = new HorizontalStackLayout { Spacing = 6, Children = { icon, label } }
        };
        pill.SetAppThemeColor(BackgroundColorProperty, Color.FromArgb("#EDE7FE"), Colors.White);

        pill.Loaded += async (_, _) =>
        {
            pill.Scale = 0.8;
            pill.Opacity = 0.4;
            await Task.WhenAll(
                pill.ScaleTo(1, 260, Easing.SpringOut),
                pill.FadeTo(1, 180));
        };

        return pill;
    }

    View BuildInactive(Tab tab)
    {
        var icon = new IconView { Kind = tab.Icon, Size = 22 };
        icon.SetAppThemeColor(IconView.ColorProperty, Color.FromArgb("#6B7280"), Color.FromArgb("#9CA3AF"));

        var hit = new Grid
        {
            BackgroundColor = Colors.Transparent,
            Children = { icon }
        };
        SemanticProperties.SetDescription(hit, tab.Label);
        ToolTipProperties.SetText(hit, tab.Label);
        hit.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () =>
            {
                await Motion.PressAsync(icon);
                await Shell.Current.GoToAsync(tab.Route, false);
            })
        });
        return hit;
    }

    Border BuildPlus()
    {
        var plus = new Border
        {
            WidthRequest = PlusSize,
            HeightRequest = PlusSize,
            StrokeShape = new Ellipse(),
            StrokeThickness = 5,
            BackgroundColor = Purple,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Start,
            Content = new IconView { Kind = "plus", Size = 26, StrokeWidth = 2.4, Color = Colors.White },
            Shadow = new Shadow { Brush = new SolidColorBrush(Purple), Opacity = 0.45f, Radius = 14, Offset = new Point(0, 4) }
        };
        // Ring in the page colour so the button looks cut into the bar.
        plus.SetAppTheme<Brush>(Border.StrokeProperty,
            new SolidColorBrush(Color.FromArgb("#F4F3FA")),
            new SolidColorBrush(Color.FromArgb("#0F1016")));

        SemanticProperties.SetDescription(plus, "Create");
        ToolTipProperties.SetText(plus, "Create");
        plus.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await ToggleMenuAsync()) });
        return plus;
    }

    async Task ToggleMenuAsync()
    {
        if (_menuOverlay is not null)
        {
            await CloseMenuAsync();
            return;
        }

        if (FindHostGrid() is not Grid host || _plus is null)
            return;

        AppSettings.Tap();
        _menuOverlay = BuildMenu(host);
        host.Children.Add(_menuOverlay);

        var card = (VisualElement)_menuOverlay.Children[1];
        _menuOverlay.Opacity = 0;
        card.Scale = 0.85;
        card.TranslationY = 24;

        await Task.WhenAll(
            _menuOverlay.FadeTo(1, 160, Easing.CubicOut),
            card.ScaleTo(1, 260, Easing.SpringOut),
            card.TranslateTo(0, 0, 220, Easing.CubicOut),
            _plus.RotateTo(45, 200, Easing.CubicOut));
    }

    async Task CloseMenuAsync()
    {
        if (_menuOverlay is null)
            return;

        var overlay = _menuOverlay;
        _menuOverlay = null;
        var card = (VisualElement)overlay.Children[1];

        await Task.WhenAll(
            overlay.FadeTo(0, 140, Easing.CubicIn),
            card.TranslateTo(0, 20, 140, Easing.CubicIn),
            _plus?.RotateTo(0, 180, Easing.CubicOut) ?? Task.CompletedTask);

        if (overlay.Parent is Grid host)
            host.Children.Remove(overlay);
    }

    Grid BuildMenu(Grid host)
    {
        var dim = new BoxView { Color = Color.FromArgb("#66000000") };
        dim.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await CloseMenuAsync()) });

        var card = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 24 },
            StrokeThickness = 1,
            Padding = 8,
            WidthRequest = 280,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.End,
            Margin = new Thickness(0, 0, 0, BarHeight + PlusSize / 2 + 24),
            Shadow = new Shadow { Brush = new SolidColorBrush(Colors.Black), Opacity = 0.35f, Radius = 24, Offset = new Point(0, 10) },
            Content = new VerticalStackLayout
            {
                Spacing = 4,
                Children =
                {
                    BuildMenuRow("target", "New habit", "Start a quest and build a streak", QuickAction.NewHabit, "//MainPage", highlighted: true),
                    BuildMenuRow("gift", "New reward", "Treat yourself for showing up", QuickAction.NewReward, "//RewardsPage", highlighted: false)
                }
            }
        };
        card.SetAppThemeColor(BackgroundColorProperty, Colors.White, Color.FromArgb("#F21A1C26"));
        card.SetAppTheme<Brush>(Border.StrokeProperty,
            new SolidColorBrush(Color.FromArgb("#E4E1F0")),
            new SolidColorBrush(Color.FromArgb("#2A2D3D")));

        var overlay = new Grid { Children = { dim, card } };
        Grid.SetRowSpan(overlay, Math.Max(1, host.RowDefinitions.Count));
        Grid.SetColumnSpan(overlay, Math.Max(1, host.ColumnDefinitions.Count));
        return overlay;
    }

    View BuildMenuRow(string icon, string title, string subtitle, QuickAction action, string route, bool highlighted)
    {
        var badge = new Border
        {
            WidthRequest = 40,
            HeightRequest = 40,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            BackgroundColor = Purple,
            Content = new IconView { Kind = icon, Size = 20, Color = Colors.White }
        };

        var titleLabel = new Label { Text = title, FontSize = 15, FontAttributes = FontAttributes.Bold };
        titleLabel.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#14121F"), Colors.White);
        var subtitleLabel = new Label { Text = subtitle, FontSize = 12 };
        subtitleLabel.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#6B7280"), Color.FromArgb("#9CA3AF"));

        var chevron = new IconView { Kind = "chevron", Size = 16 };
        chevron.SetAppThemeColor(IconView.ColorProperty, Color.FromArgb("#6B7280"), Color.FromArgb("#9CA3AF"));

        var text = new VerticalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center, Children = { titleLabel, subtitleLabel } };
        var row = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            ColumnSpacing = 12,
            Padding = new Thickness(10),
            Children = { badge, text, chevron }
        };
        Grid.SetColumn(text, 1);
        Grid.SetColumn(chevron, 2);

        var container = new Border
        {
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            Content = row
        };
        if (highlighted)
            container.SetAppThemeColor(BackgroundColorProperty, Color.FromArgb("#F1EFF8"), Color.FromArgb("#262836"));
        else
            container.BackgroundColor = Colors.Transparent;

        container.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () =>
            {
                await Motion.PressAsync(container);
                await CloseMenuAsync();
                QuickActions.Request(action);
                await Shell.Current.GoToAsync(route, false);
            })
        });
        return container;
    }

    Grid? FindHostGrid()
    {
        Element? node = this;
        while (node is not null and not ContentPage)
            node = node.Parent;
        return (node as ContentPage)?.Content as Grid;
    }
}
