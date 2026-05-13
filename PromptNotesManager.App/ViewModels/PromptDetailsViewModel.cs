using System.Windows;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;

namespace PromptNotesManager.ViewModels;

public sealed class PromptDetailsViewModel : ViewModelBase
{
    private readonly IPromptRepository _prompts;
    private readonly INavigationService _navigation;
    private readonly ILocalizationService _localization;
    private readonly IToastService _toast;
    private readonly IDialogService _dialog;

    private Prompt? _prompt;

    public PromptDetailsViewModel(
        IPromptRepository prompts,
        INavigationService navigation,
        ILocalizationService localization,
        IToastService toast,
        IDialogService dialog)
    {
        _prompts = prompts;
        _navigation = navigation;
        _localization = localization;
        _toast = toast;
        _dialog = dialog;

        BackCommand     = new RelayCommand(_navigation.NavigateBack);
        CopyCommand     = new AsyncRelayCommand(CopyAsync, () => _prompt is not null);
        EditCommand     = new RelayCommand(() =>
        {
            if (_prompt is not null)
                _navigation.NavigateTo<PromptEditorViewModel>(_prompt);
        });
        DeleteCommand   = new AsyncRelayCommand(DeleteAsync, () => _prompt is not null);
        FavoriteCommand = new AsyncRelayCommand(ToggleFavoriteAsync, () => _prompt is not null);
        PinCommand      = new AsyncRelayCommand(TogglePinAsync, () => _prompt is not null);
    }

    public Prompt? Prompt
    {
        get => _prompt;
        private set
        {
            if (SetProperty(ref _prompt, value))
            {
                CopyCommand.RaiseCanExecuteChanged();
                EditCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
                FavoriteCommand.RaiseCanExecuteChanged();
                PinCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(CategoryName));
                OnPropertyChanged(nameof(IsFavorite));
                OnPropertyChanged(nameof(IsPinned));
            }
        }
    }

    public string? CategoryName
    {
        get
        {
            if (_prompt?.Category is null) return null;
            return _localization.CurrentLanguage == AppLanguage.Arabic
                ? _prompt.Category.NameAr
                : _prompt.Category.NameEn;
        }
    }

    public bool IsFavorite => _prompt?.IsFavorite ?? false;
    public bool IsPinned   => _prompt?.IsPinned   ?? false;

    public RelayCommand BackCommand { get; }
    public AsyncRelayCommand CopyCommand { get; }
    public RelayCommand EditCommand { get; }
    public AsyncRelayCommand DeleteCommand { get; }
    public AsyncRelayCommand FavoriteCommand { get; }
    public AsyncRelayCommand PinCommand { get; }

    public override async Task InitializeAsync(object? parameter = null)
    {
        IsBusy = true;
        try
        {
            int? id = parameter switch
            {
                Prompt p => p.Id,
                int i    => i,
                _        => null
            };

            if (id is null) return;
            Prompt = await _prompts.GetByIdAsync(id.Value);
            Title = Prompt?.Title;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CopyAsync()
    {
        if (_prompt is null) return;
        try
        {
            Clipboard.SetText(_prompt.Body);
            await _prompts.RegisterUsageAsync(_prompt.Id);
            _prompt.UseCount += 1;
            OnPropertyChanged(nameof(Prompt));
            _toast.Show(_localization.Get("Toast.Copied"));
        }
        catch
        {
            // Clipboard occasionally fails when another app holds it; silently retry-able.
        }
    }

    private async Task DeleteAsync()
    {
        if (_prompt is null) return;
        var confirm = await _dialog.ShowAsync(new DialogRequest
        {
            Title = _localization.Get("Details.DeleteConfirmTitle"),
            Message = _localization.Get("Details.DeleteConfirmBody"),
            PrimaryButton = _localization.Get("Common.Delete"),
            SecondaryButton = _localization.Get("Common.Cancel"),
            Kind = DialogKind.Warning,
            IsDestructive = true
        });
        if (!confirm) return;

        await _prompts.SoftDeleteAsync(_prompt.Id);
        _navigation.NavigateBack();
    }

    private async Task ToggleFavoriteAsync()
    {
        if (_prompt is null) return;
        _prompt.IsFavorite = !_prompt.IsFavorite;
        await _prompts.SetFavoriteAsync(_prompt.Id, _prompt.IsFavorite);
        OnPropertyChanged(nameof(IsFavorite));
    }

    private async Task TogglePinAsync()
    {
        if (_prompt is null) return;
        _prompt.IsPinned = !_prompt.IsPinned;
        await _prompts.SetPinnedAsync(_prompt.Id, _prompt.IsPinned);
        OnPropertyChanged(nameof(IsPinned));
    }
}
