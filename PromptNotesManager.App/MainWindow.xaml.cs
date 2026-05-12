using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.ViewModels;

namespace PromptNotesManager;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        var services = App.Services;
        if (services is null) return;

        var localization = services.GetRequiredService<ILocalizationService>();
        FlowDirection = localization.CurrentLanguage == AppLanguage.Arabic
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;

        // Apply persisted behavior settings before the user sees the window.
        var settings = services.GetRequiredService<ISettingsRepository>();
        var alwaysOnTop = await settings.GetAsync("always-on-top");
        if (alwaysOnTop == "1") Topmost = true;

        var navigation = services.GetRequiredService<INavigationService>();
        DataContext = navigation;
        navigation.NavigateTo<MainViewModel>();
    }
}
