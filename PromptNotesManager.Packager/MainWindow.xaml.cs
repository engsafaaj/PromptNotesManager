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

        OwnerBox.Text         = _settings.Owner;
        RepoBox.Text          = _settings.Repository;
        PackageIdBox.Text     = _settings.PackageId;
        RuntimeBox.Text       = _settings.Runtime;
        ChannelBox.Text       = _settings.Channel;
        SelectComboItem(RuntimeBox, _settings.Runtime);
        SelectComboItem(ChannelBox, _settings.Channel);

        var current = _pipeline.ReadCurrentVersion();
        CurrentVersionBox.Text = current;
        NewVersionBox.Text     = BumpPatch(current);

        ArtifactsList.ItemsSource = _assets;
        RefreshAssets();

        AppendLog($"Repository root: {_pipeline.RepoRoot}");
        AppendLog($"Artifacts:       {_pipeline.ArtifactsRoot}");
        AppendLog("Ready. Run \"Check tools\" first if this is your first time.");
    }

    private string FindRepoRoot()
    {
        // Walk up from the running exe until we find the .slnx — the
        // packager works on its parent repo, not on its own bin folder.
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
        _settings.Owner         = OwnerBox.Text.Trim();
        _settings.Repository    = RepoBox.Text.Trim();
        _settings.PackageId     = PackageIdBox.Text.Trim();
        _settings.Runtime       = SelectedCombo(RuntimeBox);
        _settings.Channel       = SelectedCombo(ChannelBox);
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

    private void OnBumpVersionClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var newVersion = NewVersionBox.Text.Trim();
            if (string.IsNullOrEmpty(newVersion))
            {
                AppendLog("New version is empty — nothing to apply.");
                return;
            }
            _pipeline.WriteVersion(newVersion);
            CurrentVersionBox.Text = newVersion;
            AppendLog($"Updated <Version> in App csproj to {newVersion}.");
        }
        catch (Exception ex)
        {
            AppendLog($"FAILED to write version: {ex.Message}");
        }
    }

    private async void OnCheckToolsClick(object sender, RoutedEventArgs e)
    {
        CheckToolsButton.IsEnabled = false;
        try
        {
            var r = await _pipeline.CheckToolsAsync();
            AppendLog(r.Log);
            AppendLog(r.ExitCode == 0 ? "All tools detected." : "Some tools are missing — see above.");
        }
        finally
        {
            CheckToolsButton.IsEnabled = true;
        }
    }

    private void OnOpenReleasesClick(object sender, RoutedEventArgs e)
    {
        var path = _pipeline.ReleasesDir;
        Directory.CreateDirectory(path);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });
    }

    private void OnOpenGithubClick(object sender, RoutedEventArgs e)
    {
        var owner = OwnerBox.Text.Trim();
        var repo  = RepoBox.Text.Trim();
        var ver   = NewVersionBox.Text.Trim();
        var url   = $"https://github.com/{owner}/{repo}/releases/tag/v{ver}";
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }

    private async void OnPublishClick(object sender, RoutedEventArgs e)
    {
        PublishButton.IsEnabled = false;
        try
        {
            PersistFormToSettings();
            var version = NewVersionBox.Text.Trim();
            if (string.IsNullOrEmpty(version))
            {
                AppendLog("New version is empty — aborting.");
                return;
            }

            AppendLog($"=== Stamping version {version} into App csproj ===");
            _pipeline.WriteVersion(version);
            CurrentVersionBox.Text = version;

            AppendLog($"=== dotnet publish ({_settings.Configuration} / {_settings.Runtime}) ===");
            var publish = await _pipeline.RunPublishAsync(_settings);
            if (publish.ExitCode != 0) { AppendLog("Publish failed — stopping."); return; }

            AppendLog("=== vpk pack ===");
            var pack = await _pipeline.RunPackAsync(_settings, version);
            if (pack.ExitCode != 0) { AppendLog("vpk pack failed — stopping."); return; }
            RefreshAssets();

            AppendLog($"=== gh release create v{version} ===");
            var notes = NotesBox.Text;
            var gh    = await _pipeline.RunGhReleaseAsync(_settings, version, notes);
            if (gh.ExitCode != 0)
            {
                AppendLog("gh release failed — release files remain in ./artifacts/releases/. " +
                          "You can upload them manually if needed.");
                return;
            }

            AppendLog("=== DONE ===");
            AppendLog($"GitHub release v{version} published to {_settings.Owner}/{_settings.Repository}.");
        }
        catch (Exception ex)
        {
            AppendLog($"FAILED: {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            PublishButton.IsEnabled = true;
        }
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
