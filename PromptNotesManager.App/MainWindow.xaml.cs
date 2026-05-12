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
        // App.Services is populated in App.OnStartup before the window
        // is created (StartupUri runs after OnStartup).
        var services = App.Services;
        if (services is null) return;

        // Apply current FlowDirection — LocalizationService applies it on
        // language change, but the window was created after the initial
        // load so we sync once on Loaded.
        var localization = services.GetRequiredService<ILocalizationService>();
        FlowDirection = localization.CurrentLanguage == AppLanguage.Arabic
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;

        var vm = services.GetRequiredService<MainViewModel>();
        MainViewHost.DataContext = vm;
        await vm.InitializeAsync();
    }
}
