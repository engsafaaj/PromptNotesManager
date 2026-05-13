using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Data;
using PromptNotesManager.Data.Migrations;
using PromptNotesManager.Data.Seed;
using PromptNotesManager.Services;
using PromptNotesManager.ViewModels;
using Velopack;

namespace PromptNotesManager;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        // Velopack squirrel-style events (--squirrel-install / -firstrun /
        // -obsolete / -uninstall) must run BEFORE any WPF init. The builder
        // exits the process when it handles one of those events, so on a
        // normal launch this is a no-op.
        VelopackApp.Build().Run();

        base.OnStartup(e);

        Services = BuildServiceProvider();
        await EnsureDatabaseAsync().ConfigureAwait(true);
        await ApplyUserPreferencesAsync().ConfigureAwait(true);

        var window = new MainWindow();
        MainWindow = window;
        window.Show();

        // Kick off a background update check without blocking the UI. The
        // service will surface a toast (wired in MainWindow) if an update
        // is available.
        _ = Task.Run(async () =>
        {
            // Tiny delay so the user sees their data first.
            await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(false);
            await Services.GetRequiredService<IUpdateService>().CheckForUpdatesAsync().ConfigureAwait(false);
        });
    }

    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddPromptNotesData();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<IToastService, ToastService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IDataExchangeService, DataExchangeService>();
        services.AddSingleton<IStartupService, StartupService>();
        services.AddSingleton<IUpdateService, UpdateService>();
        services.AddSingleton<TrayIconHost>();

        services.AddSingleton<MainViewModel>();
        services.AddTransient<PromptEditorViewModel>();
        services.AddTransient<PromptDetailsViewModel>();
        services.AddTransient<SettingsViewModel>();

        return services.BuildServiceProvider();
    }

    private static async Task EnsureDatabaseAsync()
    {
        await Services.GetRequiredService<DatabaseInitializer>().EnsureCreatedAsync().ConfigureAwait(false);
        await Services.GetRequiredService<DefaultDataSeeder>().SeedAsync().ConfigureAwait(false);
    }

    private static async Task ApplyUserPreferencesAsync()
    {
        await Services.GetRequiredService<IThemeService>().LoadAsync().ConfigureAwait(false);
        await Services.GetRequiredService<ILocalizationService>().LoadAsync().ConfigureAwait(false);
    }
}
