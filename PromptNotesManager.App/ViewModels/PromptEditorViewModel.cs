using System.Collections.ObjectModel;
using System.Windows;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;

namespace PromptNotesManager.ViewModels;

public enum EditorMode
{
    Add,
    Edit
}

public sealed class PromptEditorViewModel : ViewModelBase
{
    private static readonly char[] TagSplitChars = { ',', '،' };

    private readonly IPromptRepository _prompts;
    private readonly ICategoryRepository _categories;
    private readonly INavigationService _navigation;
    private readonly ILocalizationService _localization;
    private readonly IDialogService _dialog;

    private int? _editingId;
    private EditorMode _mode = EditorMode.Add;
    private string _promptTitle = string.Empty;
    private string _body = string.Empty;
    private string _tagsText = string.Empty;
    private Category? _selectedCategory;
    private string _categoryText = string.Empty;
    private string _colorKey = NoteColor.Yellow.ToKey();
    private bool _isFavorite;
    private bool _isPinned;

    public PromptEditorViewModel(
        IPromptRepository prompts,
        ICategoryRepository categories,
        INavigationService navigation,
        ILocalizationService localization,
        IDialogService dialog)
    {
        _prompts = prompts;
        _categories = categories;
        _navigation = navigation;
        _localization = localization;
        _dialog = dialog;

        Colors = new ObservableCollection<NoteColor>(Enum.GetValues<NoteColor>());

        SaveCommand   = new AsyncRelayCommand(SaveAsync, () => !IsBusy && !string.IsNullOrWhiteSpace(PromptTitle) && !string.IsNullOrWhiteSpace(Body));
        CancelCommand = new RelayCommand(_navigation.NavigateBack);
        PickColorCommand = new RelayCommand<NoteColor?>(c =>
        {
            if (c.HasValue) ColorKey = c.Value.ToKey();
        });
    }

    public EditorMode Mode
    {
        get => _mode;
        private set => SetProperty(ref _mode, value);
    }

    public bool IsEditMode => Mode == EditorMode.Edit;

    public string PromptTitle
    {
        get => _promptTitle;
        set
        {
            if (SetProperty(ref _promptTitle, value))
                SaveCommand.RaiseCanExecuteChanged();
        }
    }

    public string Body
    {
        get => _body;
        set
        {
            if (SetProperty(ref _body, value))
            {
                SaveCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(CharCount));
            }
        }
    }

    public int CharCount => Body?.Length ?? 0;

    public string TagsText
    {
        get => _tagsText;
        set => SetProperty(ref _tagsText, value);
    }

    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<NoteColor> Colors { get; }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value) && value is not null)
                _categoryText = _localization.CurrentLanguage == AppLanguage.Arabic
                    ? value.NameAr
                    : value.NameEn;
            OnPropertyChanged(nameof(CategoryText));
        }
    }

    public string CategoryText
    {
        get => _categoryText;
        set
        {
            if (SetProperty(ref _categoryText, value ?? string.Empty))
            {
                // Match against existing category names so SelectedCategory stays
                // in sync when the user types instead of picking from the popup.
                var match = Categories.FirstOrDefault(c =>
                    string.Equals(c.NameAr.Trim(), value?.Trim(), StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(c.NameEn.Trim(), value?.Trim(), StringComparison.OrdinalIgnoreCase));
                if (match is not null && _selectedCategory != match)
                {
                    _selectedCategory = match;
                    OnPropertyChanged(nameof(SelectedCategory));
                }
            }
        }
    }

    public string ColorKey
    {
        get => _colorKey;
        set
        {
            if (SetProperty(ref _colorKey, value))
                OnPropertyChanged(nameof(SelectedColor));
        }
    }

    public NoteColor SelectedColor
    {
        get => NoteColorExtensions.FromKey(_colorKey);
        set => ColorKey = value.ToKey();
    }

    public bool IsFavorite
    {
        get => _isFavorite;
        set => SetProperty(ref _isFavorite, value);
    }

    public bool IsPinned
    {
        get => _isPinned;
        set => SetProperty(ref _isPinned, value);
    }

    public AsyncRelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand<NoteColor?> PickColorCommand { get; }

    public override async Task InitializeAsync(object? parameter = null)
    {
        IsBusy = true;
        try
        {
            await LoadCategoriesAsync();

            if (parameter is Prompt existing)
            {
                Mode = EditorMode.Edit;
                _editingId = existing.Id;
                PromptTitle = existing.Title;
                Body = existing.Body;
                TagsText = string.Join("، ", existing.Tags.Select(t => t.Name));
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == existing.CategoryId);
                ColorKey = existing.ColorKey;
                IsFavorite = existing.IsFavorite;
                IsPinned = existing.IsPinned;
            }
            else
            {
                Mode = EditorMode.Add;
                _editingId = null;
                PromptTitle = string.Empty;
                Body = string.Empty;
                TagsText = string.Empty;
                SelectedCategory = Categories.FirstOrDefault();
                ColorKey = NoteColor.Yellow.ToKey();
                IsFavorite = false;
                IsPinned = false;
            }

            // Keep the editable ComboBox text in sync with the resolved category.
            _categoryText = SelectedCategory is null
                ? string.Empty
                : (_localization.CurrentLanguage == AppLanguage.Arabic
                    ? SelectedCategory.NameAr
                    : SelectedCategory.NameEn);
            OnPropertyChanged(nameof(CategoryText));

            Title = _localization.Get(IsEditMode ? "Editor.EditTitle" : "Editor.AddTitle");
            OnPropertyChanged(nameof(IsEditMode));
        }
        finally
        {
            IsBusy = false;
            SaveCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task LoadCategoriesAsync()
    {
        Categories.Clear();
        var all = await _categories.GetAllAsync();
        foreach (var c in all)
        {
            // Exclude pseudo-categories used only as filter chips on the main list.
            if (string.Equals(c.IconKey, "all", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.IconKey, "favorite", StringComparison.OrdinalIgnoreCase))
                continue;
            Categories.Add(c);
        }
    }

    private async Task SaveAsync()
    {
        IsBusy = true;
        try
        {
            var tagNames = (TagsText ?? string.Empty)
                .Split(TagSplitChars, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            // Resolve the category: if the user typed a name that doesn't match
            // any existing entry, create it on the fly so the prompt persists
            // with a real CategoryId rather than silently dropping the choice.
            int? categoryId = SelectedCategory?.Id;
            var typed = (_categoryText ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(typed) &&
                (SelectedCategory is null ||
                 (!string.Equals(SelectedCategory.NameAr, typed, StringComparison.OrdinalIgnoreCase) &&
                  !string.Equals(SelectedCategory.NameEn, typed, StringComparison.OrdinalIgnoreCase))))
            {
                var created = await _categories.GetOrCreateAsync(typed);
                categoryId = created.Id;
                SelectedCategory = created;
                if (!Categories.Any(c => c.Id == created.Id)) Categories.Add(created);
            }

            if (IsEditMode && _editingId is int id)
            {
                var existing = await _prompts.GetByIdAsync(id);
                if (existing is null) return;

                existing.Title = PromptTitle.Trim();
                existing.Body = Body;
                existing.CategoryId = categoryId;
                existing.ColorKey = ColorKey;
                existing.IsFavorite = IsFavorite;
                existing.IsPinned = IsPinned;

                await _prompts.UpdateAsync(existing, tagNames);
            }
            else
            {
                var prompt = new Prompt
                {
                    Title = PromptTitle.Trim(),
                    Body = Body,
                    CategoryId = categoryId,
                    ColorKey = ColorKey,
                    IsFavorite = IsFavorite,
                    IsPinned = IsPinned
                };
                await _prompts.AddAsync(prompt, tagNames);
            }

            _navigation.NavigateBack();
        }
        catch (Exception ex)
        {
            await _dialog.ShowAsync(new DialogRequest
            {
                Title = _localization.Get("Common.Error"),
                Message = ex.Message,
                PrimaryButton = _localization.Get("Common.OK"),
                Kind = DialogKind.Error
            });
        }
        finally
        {
            IsBusy = false;
        }
    }
}
