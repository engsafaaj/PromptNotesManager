using System.Diagnostics;
using System.Text;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;
using PromptNotesManager.Data;
using PromptNotesManager.Data.Migrations;
using PromptNotesManager.Data.Seed;
using PromptNotesManager.Data.SQLite;
using PromptNotesManager.Services;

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
        await EmitSmokeTestAsync().ConfigureAwait(false);
    }

    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddPromptNotesData();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();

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

    /// <summary>
    /// Stage 2/3 verification only. Writes a CRUD round-trip log plus a
    /// localization round-trip log so the reviewer can confirm the
    /// SQLite layer and the resource-dictionary swap work. Removed in
    /// Stage 4 once the real UI exercises the same paths.
    /// </summary>
    private static async Task EmitSmokeTestAsync()
    {
        var log = new StringBuilder();
        var ok = true;
        try
        {
            var categories = await Services.GetRequiredService<ICategoryRepository>().GetAllAsync();
            var templates  = await Services.GetRequiredService<IPromptTemplateRepository>().GetAllAsync();
            var prompts    = Services.GetRequiredService<IPromptRepository>();

            log.AppendLine($"DB path        : {AppDataPaths.DatabaseFile}");
            log.AppendLine($"Categories     : {categories.Count}");
            log.AppendLine($"Templates      : {templates.Count}");

            var draft = new Prompt
            {
                Title    = "[smoke] CRUD round-trip",
                Body     = "تجربة برومبت لإثبات أن طبقة البيانات تعمل.",
                ColorKey = NoteColor.Green.ToKey(),
                CategoryId = categories.FirstOrDefault(c => c.NameEn == "Coding")?.Id
            };
            var newId = await prompts.AddAsync(draft, new[] { "smoke", "stage2" });
            log.AppendLine($"Add prompt     : id={newId}");

            var loaded = await prompts.GetByIdAsync(newId);
            log.AppendLine($"Get prompt     : title='{loaded?.Title}', tags=[{string.Join(",", loaded?.Tags.Select(t => t.Name) ?? Array.Empty<string>())}], color={loaded?.ColorKey}");

            loaded!.Title = "[smoke] CRUD round-trip (updated)";
            await prompts.UpdateAsync(loaded, new[] { "smoke", "updated" });
            await prompts.SetFavoriteAsync(newId, true);
            await prompts.SetPinnedAsync(newId, true);
            await prompts.RegisterUsageAsync(newId);
            var updated = await prompts.GetByIdAsync(newId);
            log.AppendLine($"Update prompt  : title='{updated?.Title}', fav={updated?.IsFavorite}, pin={updated?.IsPinned}, use={updated?.UseCount}");

            var searchHits = await prompts.SearchAsync("smoke", null, PromptFilterMode.All);
            log.AppendLine($"Search 'smoke' : {searchHits.Count} hit(s)");

            await prompts.SoftDeleteAsync(newId);
            var afterDelete = await prompts.GetAllAsync();
            log.AppendLine($"Soft-delete    : visible after delete = {afterDelete.Count(p => p.Id == newId)} (expected 0)");

            // ---- Stage 3: localization + font round-trip ----
            log.AppendLine();
            log.AppendLine("--- Stage 3: localization ---");
            var loc = Services.GetRequiredService<ILocalizationService>();
            var initial = loc.CurrentLanguage;
            log.AppendLine($"Initial       : lang={initial}, rtl={loc.IsRightToLeft}, App.Title='{loc.Get("App.Title")}'");

            await Current.Dispatcher.InvokeAsync(() =>
            {
                loc.SetLanguage(AppLanguage.Arabic);
                log.AppendLine($"AR set        : lang={loc.CurrentLanguage}, rtl={loc.IsRightToLeft}, App.Title='{loc.Get("App.Title")}', Settings.Title='{loc.Get("Settings.Title")}'");

                loc.SetLanguage(AppLanguage.English);
                log.AppendLine($"EN set        : lang={loc.CurrentLanguage}, rtl={loc.IsRightToLeft}, App.Title='{loc.Get("App.Title")}', Settings.Title='{loc.Get("Settings.Title")}'");

                // Restore to whatever the user had selected.
                loc.SetLanguage(initial);

                // Tajawal font sanity check — confirms the embedded TTF is reachable.
                if (Current.Resources["AppFontFamily"] is System.Windows.Media.FontFamily ff)
                {
                    var faces = ff.GetTypefaces();
                    log.AppendLine($"Tajawal font  : source='{ff.Source}', typefaces={faces.Count}");
                }
                else
                {
                    log.AppendLine("Tajawal font  : AppFontFamily resource not found");
                }
            });
        }
        catch (Exception ex)
        {
            ok = false;
            log.AppendLine($"FAILED: {ex.GetType().Name}: {ex.Message}");
            log.AppendLine(ex.StackTrace);
        }

        log.Insert(0, $"=== Smoke-test @ {DateTime.Now:O} ===\nresult: {(ok ? "OK" : "FAIL")}\n\n");
        var logPath = System.IO.Path.Combine(AppDataPaths.AppDataFolder, "prompt_notes.smoke.log");
        try
        {
            await System.IO.File.WriteAllTextAsync(logPath, log.ToString());
        }
        catch
        {
            // smoke-test write failure is non-fatal
        }
        Debug.WriteLine(log.ToString());
    }
}
