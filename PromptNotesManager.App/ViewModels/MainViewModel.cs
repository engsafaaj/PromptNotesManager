using System.Collections.ObjectModel;
using System.Windows;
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
    private readonly IToastService _toast;
    private readonly IDialogService _dialog;

    private CategoryChipViewModel? _selectedChip;
    private string _searchQuery = string.Empty;

    public MainViewModel(
        IPromptRepository prompts,
        ICategoryRepository categories,
        ILocalizationService localization,
        INavigationService navigation,
        IToastService toast,
        IDialogService dialog)
    {
        _prompts = prompts;
        _categories = categories;
        _localization = localization;
        _navigation = navigation;
        _toast = toast;
        _dialog = dialog;

        SelectChipCommand    = new RelayCommand<CategoryChipViewModel>(SelectChip);
        AddPromptCommand     = new RelayCommand(() => _navigation.NavigateTo<PromptEditorViewModel>());
        OpenPromptCommand    = new RelayCommand<Prompt>(p =>
        {
            if (p is not null) _navigation.NavigateTo<PromptDetailsViewModel>(p);
        });
        CopyPromptCommand     = new RelayCommand<Prompt>(p => _ = CopyAsync(p));
        ToggleFavoriteCommand = new RelayCommand<Prompt>(p => _ = ToggleFavoriteAsync(p));
        TogglePinCommand      = new RelayCommand<Prompt>(p => _ = TogglePinAsync(p));
        DeletePromptCommand   = new RelayCommand<Prompt>(p => _ = DeletePromptAsync(p));
        OpenSettingsCommand   = new RelayCommand(() => _navigation.NavigateTo<SettingsViewModel>());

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
    public RelayCommand<Prompt> CopyPromptCommand { get; }
    public RelayCommand<Prompt> ToggleFavoriteCommand { get; }
    public RelayCommand<Prompt> TogglePinCommand { get; }
    public RelayCommand<Prompt> DeletePromptCommand { get; }
    public RelayCommand OpenSettingsCommand { get; }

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

    private async Task CopyAsync(Prompt? p)
    {
        if (p is null) return;
        try
        {
            Clipboard.SetText(p.Body);
            await _prompts.RegisterUsageAsync(p.Id);
            p.UseCount += 1;
            _toast.Show(_localization.Get("Toast.Copied"));
        }
        catch
        {
            // Clipboard occasionally locked by another app; silently retryable.
        }
    }

    private async Task ToggleFavoriteAsync(Prompt? p)
    {
        if (p is null) return;
        p.IsFavorite = !p.IsFavorite;
        await _prompts.SetFavoriteAsync(p.Id, p.IsFavorite);
        // If the Favorite filter is active, the row may drop out / appear; refresh.
        if (SelectedChip?.Kind == ChipKind.FavoriteCategory)
            await ReloadPromptsAsync();
        else
            ReplaceInList(p);
    }

    private async Task TogglePinAsync(Prompt? p)
    {
        if (p is null) return;
        p.IsPinned = !p.IsPinned;
        await _prompts.SetPinnedAsync(p.Id, p.IsPinned);
        // Pin order changed — re-fetch so pinned items float to the top.
        await ReloadPromptsAsync();
    }

    private void ReplaceInList(Prompt p)
    {
        var idx = -1;
        for (var i = 0; i < Prompts.Count; i++)
            if (Prompts[i].Id == p.Id) { idx = i; break; }
        if (idx < 0) return;
        Prompts[idx] = p;
    }

    private async void OnNavigationChanged(object? sender, EventArgs e)
    {
        if (_navigation.CurrentView == this && Chips.Count > 0)
            await ReloadPromptsAsync();
    }

    private async Task DeletePromptAsync(Prompt? p)
    {
        if (p is null) return;
        var confirm = await _dialog.ShowAsync(new DialogRequest
        {
            Title = _localization.Get("Details.DeleteConfirmTitle"),
            Message = _localization.Get("Details.DeleteConfirmBody"),
            PrimaryButton = _localization.Get("Common.Delete"),
            SecondaryButton = _localization.Get("Common.Cancel"),
            Kind = DialogKind.Warning,
            IsDestructive = true
        });
        if (!confirm)
        {
            // User cancelled — make sure the swiped-away card returns to the list.
            await ReloadPromptsAsync();
            return;
        }
        await _prompts.SoftDeleteAsync(p.Id);
        Prompts.Remove(p);
        OnPropertyChanged(nameof(IsEmpty));
    }
}
