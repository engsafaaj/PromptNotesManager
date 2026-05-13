using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace PromptNotesManager.Packager;

public partial class MainWindow : Window
{
    private readonly PackagerSettings _settings = PackagerSettings.Load();
    private readonly Pipeline _pipeline;
    private readonly ObservableCollection<ReleaseAsset> _assets = new();

    public MainWindow()
    {
        InitializeComponent();
        _pipeline = new Pipeline(FindRepoRoot());
        _pipeline.OnLine = AppendLog;

        PackageIdBox.Text = _settings.PackageId;
        SelectComboItem(RuntimeBox, _settings.Runtime);
        SelectComboItem(ChannelBox, _settings.Channel);

        var current = _pipeline.ReadCurrentVersion();
        CurrentVersionBox.Text = current;
        NewVersionBox.Text     = BumpPatch(current);

        ArtifactsList.ItemsSource = _assets;
        RefreshAssets();

        AppendLog($"Repository root: {_pipeline.RepoRoot}");
        AppendLog($"Artifacts:       {_pipeline.ArtifactsRoot}");
        AppendLog("Ready.");
    }

    private string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.EnumerateFiles("PromptNotesManager.slnx").Any() ||
                dir.EnumerateFiles("PromptNotesManager.sln").Any())
                return dir.FullName;
            dir = dir.Parent;
        }
        return Environment.CurrentDirectory;
    }

    private static void SelectComboItem(ComboBox combo, string value)
    {
        foreach (ComboBoxItem item in combo.Items)
        {
            if ((item.Content?.ToString() ?? "") == value)
            {
                combo.SelectedItem = item;
                return;
            }
        }
        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
    }

    private string SelectedCombo(ComboBox combo) =>
        (combo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? combo.Text;

    private void AppendLog(string line)
    {
        Dispatcher.Invoke(() =>
        {
            LogBox.AppendText(line);
            LogBox.AppendText(Environment.NewLine);
            LogScroller.ScrollToEnd();
        });
    }

    private void RefreshAssets()
    {
        _assets.Clear();
        foreach (var f in _pipeline.EnumerateReleaseAssets())
            _assets.Add(new ReleaseAsset(f));
        ArtifactsEmpty.Visibility = _assets.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void PersistFormToSettings()
    {
        _settings.PackageId = PackageIdBox.Text.Trim();
        _settings.Runtime   = SelectedCombo(RuntimeBox);
        _settings.Channel   = SelectedCombo(ChannelBox);
        _settings.Save();
    }

    private static string BumpPatch(string version)
    {
        var parts = version.Split('.');
        if (parts.Length >= 3 && int.TryParse(parts[2], out var patch))
        {
            parts[2] = (patch + 1).ToString();
            return string.Join(".", parts);
        }
        return version;
    }

    // ---------------- Button handlers ----------------

    /// <summary>
    /// One-click bump: increment the patch number against whatever is
    /// currently in the App csproj, write it back, and reflect it in the UI.
    /// </summary>
    private void OnBumpVersionClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var current  = _pipeline.ReadCurrentVersion();
            var bumped   = BumpPatch(current);
            _pipeline.WriteVersion(bumped);

            CurrentVersionBox.Text = bumped;
            NewVersionBox.Text     = BumpPatch(bumped);

            AppendLog($"Bumped version: {current} → {bumped}");
        }
        catch (Exception ex)
        {
            AppendLog($"FAILED to bump version: {ex.Message}");
        }
    }

    private async void OnBuildClick(object sender, RoutedEventArgs e)
    {
        BuildButton.IsEnabled       = false;
        BumpVersionButton.IsEnabled = false;
        try
        {
            PersistFormToSettings();

            // Use whatever version the user typed; if empty, fall back to csproj.
            var version = NewVersionBox.Text.Trim();
            if (string.IsNullOrEmpty(version)) version = _pipeline.ReadCurrentVersion();

            // Make sure the csproj reflects the version we're about to ship.
            _pipeline.WriteVersion(version);
            CurrentVersionBox.Text = version;

            AppendLog("=== cleaning previous artifacts ===");
            _pipeline.CleanArtifacts();
            RefreshAssets();

            AppendLog($"=== dotnet publish ({_settings.Configuration} / {_settings.Runtime}) ===");
            var publish = await _pipeline.RunPublishAsync(_settings);
            if (publish.ExitCode != 0) { AppendLog("Publish failed — stopping."); return; }

            AppendLog("=== vpk pack ===");
            var pack = await _pipeline.RunPackAsync(_settings, version);
            if (pack.ExitCode != 0) { AppendLog("vpk pack failed — stopping."); return; }

            RefreshAssets();
            AppendLog($"=== DONE — Velopack v{version} written to {_pipeline.ReleasesDir} ===");
        }
        catch (Exception ex)
        {
            AppendLog($"FAILED: {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            BuildButton.IsEnabled       = true;
            BumpVersionButton.IsEnabled = true;
        }
    }

    private void OnOpenReleasesClick(object sender, RoutedEventArgs e)
    {
        var path = _pipeline.ReleasesDir;
        Directory.CreateDirectory(path);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });
    }

    public sealed record ReleaseAsset(FileInfo File)
    {
        public string Name => File.Name;
        public string LengthDisplay => FormatBytes(File.Length);

        private static string FormatBytes(long b)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            double size = b;
            var u = 0;
            while (size >= 1024 && u < units.Length - 1) { size /= 1024; u++; }
            return $"{size:N1} {units[u]}";
        }
    }
}
