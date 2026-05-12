using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Data;
using PromptNotesManager.Data.Migrations;
using PromptNotesManager.Data.Seed;
using PromptNotesManager.Services;
using PromptNotesManager.ViewModels;

namespace PromptNotesManager;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Services = BuildServiceProvider();
        await EnsureDatabaseAsync().ConfigureAwait(false);
        await ApplyUserPreferencesAsync().ConfigureAwait(false);
    }

    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddPromptNotesData();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<IToastService, ToastService>();

        // View models. MainViewModel is a singleton so its state (selected
        // chip / search query / prompts list) survives navigating into
        // the editor or details view and back. The other VMs are
        // transient — each visit to add/edit/details starts fresh.
        services.AddSingleton<MainViewModel>();
        services.AddTransient<PromptEditorViewModel>();
        services.AddTransient<PromptDetailsViewModel>();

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
