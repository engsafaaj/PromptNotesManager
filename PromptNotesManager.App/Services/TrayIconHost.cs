using System.Diagnostics;
using System.Drawing;
using System.Windows;
using PromptNotesManager.Core.Interfaces;
using Application = System.Windows.Application;

namespace PromptNotesManager.Services;

/// <summary>
/// Drives a single <see cref="System.Windows.Forms.NotifyIcon"/> on behalf
/// of the WPF main window. Attached once from <see cref="MainWindow"/>'s
/// Loaded handler; the setting is re-read on demand from
/// <see cref="SettingsViewModel"/>.
/// </summary>
public sealed class TrayIconHost : IDisposable
{
    private const string SettingKeyMinimizeToTray = "minimize-to-tray";

    private readonly ISettingsRepository _settings;
    private readonly ILocalizationService _localization;

    private System.Windows.Forms.NotifyIcon? _icon;
    private Window? _window;
    private bool _trayEnabled;
    private bool _suppressClose;

    public TrayIconHost(ISettingsRepository settings, ILocalizationService localization)
    {
        _settings = settings;
        _localization = localization;
    }

    public void Attach(Window window)
    {
        if (_window is not null) return; // idempotent
        _window = window;

        _icon = new System.Windows.Forms.NotifyIcon
        {
            Icon = LoadAppIcon(),
            Visible = false,
            Text = _localization.Get("App.Title")
        };
        _icon.DoubleClick += (_, _) => RestoreWindow();

        var menu = new System.Windows.Forms.ContextMenuStrip();
        menu.Items.Add(_localization.Get("App.Title")).Enabled = false;
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        menu.Items.Add("Show").Click += (_, _) => RestoreWindow();
        menu.Items.Add("Exit").Click += (_, _) =>
        {
            _suppressClose = false;
            _icon.Visible = false;
            Application.Current.Shutdown();
        };
        _icon.ContextMenuStrip = menu;

        _window.StateChanged += OnWindowStateChanged;
        _window.Closing += OnWindowClosing;
        _localization.LanguageChanged += (_, _) =>
        {
            if (_icon is not null) _icon.Text = _localization.Get("App.Title");
        };
    }

    /// <summary>
    /// Re-reads the "minimize-to-tray" preference. Call this on startup
    /// and whenever Settings flips it.
    /// </summary>
    public async Task RefreshAsync()
    {
        var raw = await _settings.GetAsync(SettingKeyMinimizeToTray);
        _trayEnabled = raw == "1";
    }

    public void Dispose()
    {
        if (_icon is null) return;
        _icon.Visible = false;
        _icon.Dispose();
        _icon = null;
    }

    private void OnWindowStateChanged(object? sender, EventArgs e)
    {
        if (_window is null || _icon is null) return;
        if (_window.WindowState != WindowState.Minimized) return;
        if (!_trayEnabled) return;

        _window.Hide();
        _icon.Visible = true;
        _icon.ShowBalloonTip(1500,
            _localization.Get("App.Title"),
            _localization.Get("App.Tagline"),
            System.Windows.Forms.ToolTipIcon.None);
    }

    private void OnWindowClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_window is null) return;
        if (!_trayEnabled || _suppressClose) return;

        // Closing while tray is enabled = hide-to-tray instead of exiting.
        e.Cancel = true;
        _window.WindowState = WindowState.Minimized;
    }

    private void RestoreWindow()
    {
        if (_window is null || _icon is null) return;
        _icon.Visible = false;
        _window.Show();
        if (_window.WindowState == WindowState.Minimized)
            _window.WindowState = WindowState.Normal;
        _window.Activate();
    }

    private static Icon LoadAppIcon()
    {
        try
        {
            var exe = Process.GetCurrentProcess().MainModule?.FileName;
            if (!string.IsNullOrEmpty(exe))
            {
                var extracted = Icon.ExtractAssociatedIcon(exe);
                if (extracted is not null) return extracted;
            }
        }
        catch { /* fall through to system icon */ }
        return SystemIcons.Application;
    }
}
