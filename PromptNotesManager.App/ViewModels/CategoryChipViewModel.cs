using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;

namespace PromptNotesManager.ViewModels;

public enum ChipKind
{
    AllCategory,
    FavoriteCategory,
    Category
}

public sealed class CategoryChipViewModel : ObservableObject
{
    private readonly ILocalizationService _localization;
    private readonly Category? _category;
    private bool _isSelected;

    public CategoryChipViewModel(ChipKind kind, Category? category, ILocalizationService localization)
    {
        Kind = kind;
        _category = category;
        _localization = localization;
        _localization.LanguageChanged += (_, _) => OnPropertyChanged(nameof(DisplayName));
    }

    public ChipKind Kind { get; }
    public int? CategoryId => Kind == ChipKind.Category ? _category?.Id : null;
    public string? IconKey => _category?.IconKey;

    public string DisplayName
    {
        get
        {
            if (_category is null)
            {
                return Kind switch
                {
                    ChipKind.AllCategory      => _localization.Get("Category.All"),
                    ChipKind.FavoriteCategory => _localization.Get("Category.Favorites"),
                    _ => string.Empty
                };
            }

            return _localization.CurrentLanguage == AppLanguage.Arabic
                ? _category.NameAr
                : _category.NameEn;
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public PromptFilterMode ToFilterMode() => Kind switch
    {
        ChipKind.FavoriteCategory => PromptFilterMode.Favorite,
        _                         => PromptFilterMode.All
    };
}
