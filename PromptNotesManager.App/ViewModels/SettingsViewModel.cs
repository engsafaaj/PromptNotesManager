using System.Diagnostics;
using System.Reflection;
using System.Windows;
using Microsoft.Win32;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Data.SQLite;
using PromptNotesManager.Services;

namespace PromptNotesManager.ViewModels;

public sealed class SettingsViewModel : ViewModelBase
{
    private const string SettingKeyAlwaysOnTop    = "always-on-top";
    private const string SettingKeyMinimizeToTray = "minimize-to-tray";

    private readonly IThemeService _theme;
    private readonly ILocalizationService _localization;
    private readonly INavigationService _navigation;
    private readonly ISettingsRepository _settings;
    private readonly IStartupService _startup;
    private readonly IDataExchangeService _dataExchange;
    private readonly IToastService _toast;
    private readonly TrayIconHost _tray;
    private readonly IUpdateService _updates;

    private bool _isLightTheme;
    private bool _isDarkTheme;
    private bool _isArabic;
    private bool _isEnglish;
    private bool _alwaysOnTop;
    private bool _minimizeToTray;
    private bool _startWithWindows;

    public SettingsViewModel(
        IThemeService theme,
        ILocalizationService localization,
        INavigationService navigation,
        ISettingsRepository settings,
        IStartupService startup,
        IDataExchangeService dataExchange,
        IToastService toast,
        TrayIconHost tray,
        IUpdateService updates)
    {
        _theme = theme;
        _localization = localization;
        _navigation = navigation;
        _settings = settings;
        _startup = startup;
        _dataExchange = dataExchange;
        _toast = toast;
        _tray = tray;
        _updates = updates;

        BackCommand   = new RelayCommand(_navigation.NavigateBack);
        ExportCommand = new AsyncRelayCommand(ExportAsync);
        ImportCommand = new AsyncRelayCommand(ImportAsync);
        BackupCommand = new AsyncRelayCommand(BackupAsync);
        CheckUpdatesCommand = new AsyncRelayCommand(CheckUpdatesAsync, () => !IsBusy);
        InstallUpdateCommand = new AsyncRelayCommand(InstallUpdateAsync,
            () => _updates.Status.State == UpdateState.Available || _updates.Status.State == UpdateState.Ready);

        _updates.StatusChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(UpdateStatusLabel));
            OnPropertyChanged(nameof(UpdateAvailable));
            CheckUpdatesCommand.RaiseCanExecuteChanged();
            InstallUpdateCommand.RaiseCanExecuteChanged();
        };
    }

    public bool IsLightTheme
    {
        get => _isLightTheme;
        set
        {
            if (!SetProperty(ref _isLightTheme, value) || !value) return;
            _isDarkTheme = false;
            OnPropertyChanged(nameof(IsDarkTheme));
            _theme.SetTheme(AppTheme.Light);
        }
    }

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (!SetProperty(ref _isDarkTheme, value) || !value) return;
            _isLightTheme = false;
            OnPropertyChanged(nameof(IsLightTheme));
            _theme.SetTheme(AppTheme.Dark);
        }
    }

    public bool IsArabic
    {
        get => _isArabic;
        set
        {
            if (!SetProperty(ref _isArabic, value) || !value) return;
            _isEnglish = false;
            OnPropertyChanged(nameof(IsEnglish));
            _localization.SetLanguage(AppLanguage.Arabic);
        }
    }

    public bool IsEnglish
    {
        get => _isEnglish;
        set
        {
            if (!SetProperty(ref _isEnglish, value) || !value) return;
            _isArabic = false;
            OnPropertyChanged(nameof(IsArabic));
            _localization.SetLanguage(AppLanguage.English);
        }
    }

    public bool AlwaysOnTop
    {
        get => _alwaysOnTop;
        set
        {
            if (!SetProperty(ref _alwaysOnTop, value)) return;
            ApplyAlwaysOnTop(value);
            _ = _settings.SetAsync(SettingKeyAlwaysOnTop, value ? "1" : "0");
        }
    }

    public bool MinimizeToTray
    {
        get => _minimizeToTray;
        set
        {
            if (!SetProperty(ref _minimizeToTray, value)) return;
            _ = PersistTrayAsync(value);
        }
    }

    private async Task PersistTrayAsync(bool enabled)
    {
        await _settings.SetAsync(SettingKeyMinimizeToTray, enabled ? "1" : "0");
        await _tray.RefreshAsync();
    }

    public bool StartWithWindows
    {
        get => _startWithWindows;
        set
        {
            if (!SetProperty(ref _startWithWindows, value)) return;
            try
            {
                if (value)
                {
                    var exe = Process.GetCurrentProcess().MainModule?.FileName;
                    if (!string.IsNullOrEmpty(exe))
                        _startup.Register(exe);
                }
                else
                {
                    _startup.Unregister();
                }
            }
            catch (Exception ex)
            {
                _toast.Show(ex.Message);
                _startWithWindows = !value;
                OnPropertyChanged();
            }
        }
    }

    public string AppName => "Prompt Notes Manager";

    public string AppVersion =>
        Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "0.1.0";

    public string DatabasePath => AppDataPaths.DatabaseFile;

    public RelayCommand BackCommand { get; }
    public AsyncRelayCommand ExportCommand { get; }
    public AsyncRelayCommand ImportCommand { get; }
    public AsyncRelayCommand BackupCommand { get; }
    public AsyncRelayCommand CheckUpdatesCommand { get; }
    public AsyncRelayCommand InstallUpdateCommand { get; }

    public bool UpdateAvailable =>
        _updates.Status.State == UpdateState.Available ||
        _updates.Status.State == UpdateState.Ready;

    public string UpdateStatusLabel
    {
        get
        {
            var s = _updates.Status;
            return s.State switch
            {
                UpdateState.Idle        => _localization.Get("Update.Status.Idle"),
                UpdateState.Checking    => _localization.Get("Update.Status.Checking"),
                UpdateState.UpToDate    => _localization.Get("Update.Status.UpToDate"),
                UpdateState.Available   => string.Format(_localization.Get("Update.Status.Available"), s.AvailableVersion ?? "?"),
                UpdateState.Downloading => _localization.Get("Update.Status.Downloading"),
                UpdateState.Ready       => _localization.Get("Update.Status.Ready"),
                UpdateState.Failed      => string.Format(_localization.Get("Update.Status.Failed"), s.Message ?? ""),
                UpdateState.Unsupported => _localization.Get("Update.Status.Unsupported"),
                _ => string.Empty
            };
        }
    }

    private async Task CheckUpdatesAsync()  => await _updates.CheckForUpdatesAsync();
    private async Task InstallUpdateAsync() => await _updates.DownloadAndApplyAsync();

    public override async Task InitializeAsync(object? parameter = null)
    {
        _isLightTheme = _theme.CurrentTheme == AppTheme.Light;
        _isDarkTheme  = _theme.CurrentTheme == AppTheme.Dark;
        _isArabic     = _localization.CurrentLanguage == AppLanguage.Arabic;
        _isEnglish    = _localization.CurrentLanguage == AppLanguage.English;

        var aot = await _settings.GetAsync(SettingKeyAlwaysOnTop);
        _alwaysOnTop = aot == "1";

        var mtt = await _settings.GetAsync(SettingKeyMinimizeToTray);
        _minimizeToTray = mtt == "1";

        _startWithWindows = _startup.IsRegistered();

        OnPropertyChanged(nameof(IsLightTheme));
        OnPropertyChanged(nameof(IsDarkTheme));
        OnPropertyChanged(nameof(IsArabic));
        OnPropertyChanged(nameof(IsEnglish));
        OnPropertyChanged(nameof(AlwaysOnTop));
        OnPropertyChanged(nameof(MinimizeToTray));
        OnPropertyChanged(nameof(StartWithWindows));
        OnPropertyChanged(nameof(AppVersion));
        OnPropertyChanged(nameof(DatabasePath));
        OnPropertyChanged(nameof(UpdateStatusLabel));
        OnPropertyChanged(nameof(UpdateAvailable));
    }

    private static void ApplyAlwaysOnTop(bool topmost)
    {
        if (Application.Current?.MainWindow is { } main)
            main.Topmost = topmost;
    }

    private async Task ExportAsync()
    {
        var dlg = new SaveFileDialog
        {
            Title = "Export prompts",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            FileName = $"prompt-notes-{DateTime.Now:yyyyMMdd-HHmm}.json"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            var count = await _dataExchange.ExportPromptsAsync(dlg.FileName);
            _toast.Show($"{count}  ✓");
        }
        catch (Exception ex)
        {
            _toast.Show(ex.Message);
        }
    }

    private async Task ImportAsync()
    {
        var dlg = new OpenFileDialog
        {
            Title = "Import prompts",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            var count = await _dataExchange.ImportPromptsAsync(dlg.FileName);
            _toast.Show($"{count}  ✓");
        }
        catch (Exception ex)
        {
            _toast.Show(ex.Message);
        }
    }

    private async Task BackupAsync()
    {
        var dlg = new SaveFileDialog
        {
            Title = "Backup database",
            Filter = "SQLite (*.db)|*.db|All files (*.*)|*.*",
            FileName = $"prompt-notes-backup-{DateTime.Now:yyyyMMdd-HHmm}.db"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            await _dataExchange.BackupDatabaseAsync(dlg.FileName);
            _toast.Show("✓");
        }
        catch (Exception ex)
        {
            _toast.Show(ex.Message);
        }
    }
}
