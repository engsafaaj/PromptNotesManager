using System.Diagnostics;
using PromptNotesManager.Core.Interfaces;
using Velopack;
using Velopack.Sources;

namespace PromptNotesManager.Services;

public sealed class UpdateService : IUpdateService
{
    // The single source of truth for the update channel. Public repo => no
    // token needed by end users; the Packager is the only side that needs
    // write credentials, and it uses gh CLI rather than embedded tokens.
    private const string GithubRepoUrl = "https://github.com/engsafaaj/PromptNotesManager";

    private UpdateInfo? _pending;
    private UpdateManager? _manager;

    public UpdateStatus Status { get; } = new();
    public event EventHandler<UpdateStatus>? StatusChanged;

    public async Task CheckForUpdatesAsync(CancellationToken ct = default)
    {
        try
        {
            SetState(UpdateState.Checking);

            var mgr = ResolveManager();
            if (mgr is null) { SetState(UpdateState.Unsupported, message: "Updates require an installed build"); return; }

            _pending = await mgr.CheckForUpdatesAsync().ConfigureAwait(false);
            if (_pending is null)
                SetState(UpdateState.UpToDate);
            else
                SetState(UpdateState.Available, _pending.TargetFullRelease?.Version?.ToString());
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UpdateService] CheckForUpdates failed: {ex}");
            SetState(UpdateState.Failed, message: ex.Message);
        }
    }

    public async Task DownloadAndApplyAsync(CancellationToken ct = default)
    {
        if (_pending is null) return;
        var mgr = ResolveManager();
        if (mgr is null) { SetState(UpdateState.Unsupported, message: "Updates require an installed build"); return; }

        try
        {
            SetState(UpdateState.Downloading, Status.AvailableVersion);
            await mgr.DownloadUpdatesAsync(_pending).ConfigureAwait(false);
            SetState(UpdateState.Ready, Status.AvailableVersion);

            // Re-launches the app on the new version after applying.
            mgr.ApplyUpdatesAndRestart(_pending);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UpdateService] DownloadAndApply failed: {ex}");
            SetState(UpdateState.Failed, message: ex.Message);
        }
    }

    private UpdateManager? ResolveManager()
    {
        if (_manager is not null) return _manager;

        try
        {
            var source = new GithubSource(GithubRepoUrl, accessToken: null, prerelease: false);
            _manager = new UpdateManager(source);
            // .IsInstalled returns false in dev builds; treat that as "not supported".
            if (!_manager.IsInstalled) return null;
            return _manager;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UpdateService] Manager construction failed: {ex}");
            return null;
        }
    }

    private void SetState(UpdateState state, string? version = null, string? message = null)
    {
        Status.State = state;
        Status.AvailableVersion = version;
        Status.Message = message;
        StatusChanged?.Invoke(this, Status);
    }
}
