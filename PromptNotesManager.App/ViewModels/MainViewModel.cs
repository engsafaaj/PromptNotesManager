using System.Collections.ObjectModel;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;

namespace PromptNotesManager.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly IPromptRepository _prompts;
    private readonly ICategoryRepository _categories;
    private readonly ILocalizationService _localization;

    private CategoryChipViewModel? _selectedChip;
    private string _searchQuery = string.Empty;

    public MainViewModel(
        IPromptRepository prompts,
        ICategoryRepository categories,
        ILocalizationService localization)
    {
        _prompts = prompts;
        _categories = categories;
        _localization = localization;

        SelectChipCommand = new RelayCommand<CategoryChipViewModel>(SelectChip);
        AddPromptCommand  = new RelayCommand(() => { /* Stage 5 wires the editor navigation. */ });

        _localization.LanguageChanged += (_, _) => OnPropertyChanged(nameof(IsEmpty));
    }

    public ObservableCollection<CategoryChipViewModel> Chips { get; } = new();
    public ObservableCollection<Prompt> Prompts { get; } = new();

    public CategoryChipViewModel? SelectedChip
    {
        get => _selectedChip;
        private set
        {
            if (SetProperty(ref _selectedChip, value) && value is not null)
                _ = ReloadPromptsAsync();
        }
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
                _ = ReloadPromptsAsync();
        }
    }

    public bool IsEmpty => Prompts.Count == 0;

    public RelayCommand<CategoryChipViewModel> SelectChipCommand { get; }
    public RelayCommand AddPromptCommand { get; }

    public override async Task InitializeAsync(object? parameter = null)
    {
        IsBusy = true;
        try
        {
            await LoadChipsAsync();
            await ReloadPromptsAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadChipsAsync()
    {
        Chips.Clear();

        var allChip = new CategoryChipViewModel(ChipKind.AllCategory, null, _localization);
        var favChip = new CategoryChipViewModel(ChipKind.FavoriteCategory, null, _localization);
        Chips.Add(allChip);
        Chips.Add(favChip);

        var categories = await _categories.GetAllAsync();
        foreach (var category in categories)
        {
            // The seed includes synthetic "All" / "Favorites" rows; skip them
            // here because they're already represented as filter chips above.
            if (string.Equals(category.IconKey, "all", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(category.IconKey, "favorite", StringComparison.OrdinalIgnoreCase))
                continue;

            Chips.Add(new CategoryChipViewModel(ChipKind.Category, category, _localization));
        }

        SelectedChip = allChip;
        allChip.IsSelected = true;
    }

    private void SelectChip(CategoryChipViewModel? chip)
    {
        if (chip is null || chip == SelectedChip) return;
        foreach (var c in Chips) c.IsSelected = false;
        chip.IsSelected = true;
        SelectedChip = chip;
    }

    private async Task ReloadPromptsAsync()
    {
        var filter = SelectedChip?.ToFilterMode() ?? PromptFilterMode.All;
        var categoryId = SelectedChip?.CategoryId;
        var query = string.IsNullOrWhiteSpace(SearchQuery) ? null : SearchQuery;

        var loaded = await _prompts.SearchAsync(query, categoryId, filter);
        Prompts.Clear();
        foreach (var p in loaded) Prompts.Add(p);
        OnPropertyChanged(nameof(IsEmpty));
    }
}
