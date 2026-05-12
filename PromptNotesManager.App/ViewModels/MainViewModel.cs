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
    private readonly INavigationService _navigation;

    private CategoryChipViewModel? _selectedChip;
    private string _searchQuery = string.Empty;

    public MainViewModel(
        IPromptRepository prompts,
        ICategoryRepository categories,
        ILocalizationService localization,
        INavigationService navigation)
    {
        _prompts = prompts;
        _categories = categories;
        _localization = localization;
        _navigation = navigation;

        SelectChipCommand  = new RelayCommand<CategoryChipViewModel>(SelectChip);
        AddPromptCommand   = new RelayCommand(() => _navigation.NavigateTo<PromptEditorViewModel>());
        OpenPromptCommand  = new RelayCommand<Prompt>(p =>
        {
            if (p is not null) _navigation.NavigateTo<PromptDetailsViewModel>(p);
        });

        _localization.LanguageChanged += (_, _) => OnPropertyChanged(nameof(IsEmpty));
        _navigation.CurrentViewChanged += OnNavigationChanged;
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
    public RelayCommand<Prompt> OpenPromptCommand { get; }

    public override async Task InitializeAsync(object? parameter = null)
    {
        if (Chips.Count > 0)
        {
            await ReloadPromptsAsync();
            return;
        }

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

    private async void OnNavigationChanged(object? sender, EventArgs e)
    {
        // When we become the current view again (e.g. after editor save +
        // NavigateBack), refresh the prompts list so new/edited/deleted
        // rows show up. Chips are loaded once and don't need to re-fetch.
        if (_navigation.CurrentView == this && Chips.Count > 0)
            await ReloadPromptsAsync();
    }
}
