using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Data.Migrations;
using PromptNotesManager.Data.Repositories;
using PromptNotesManager.Data.Seed;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPromptNotesData(this IServiceCollection services, string? databasePath = null)
    {
        services.AddSingleton<ISqliteConnectionFactory>(_ => new SqliteConnectionFactory(databasePath));

        services.AddSingleton<DatabaseInitializer>();
        services.AddSingleton<DefaultDataSeeder>();

        services.AddSingleton<IPromptRepository, PromptRepository>();
        services.AddSingleton<ICategoryRepository, CategoryRepository>();
        services.AddSingleton<ITagRepository, TagRepository>();
        services.AddSingleton<ISettingsRepository, SettingsRepository>();
        services.AddSingleton<IPromptTemplateRepository, PromptTemplateRepository>();

        return services;
    }
}
