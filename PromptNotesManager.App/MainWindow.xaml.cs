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

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var services = App.Services;
        if (services is null) return;

        // Sync FlowDirection from the localization service (it applies it to
        // any already-open Windows; we set it here too in case this Window
        // was created after the initial language load).
        var localization = services.GetRequiredService<ILocalizationService>();
        FlowDirection = localization.CurrentLanguage == AppLanguage.Arabic
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;

        // The Window binds to NavigationService.CurrentView; start by
        // navigating to MainViewModel so something is shown immediately.
        var navigation = services.GetRequiredService<INavigationService>();
        DataContext = navigation;
        navigation.NavigateTo<MainViewModel>();
    }
}
