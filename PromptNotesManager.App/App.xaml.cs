using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Services;

namespace PromptNotesManager;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Services = BuildServiceProvider();
    }

    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        // Service skeletons (Stage 1). Persistence wires up once ISettingsRepository lands in Stage 2.
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();

        return services.BuildServiceProvider();
    }
}
