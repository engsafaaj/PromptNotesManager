namespace PromptNotesManager.Core.Interfaces;

public enum UpdateState
{
    Idle,
    Checking,
    UpToDate,
    Available,
    Downloading,
    Ready,
    Failed,
    Unsupported
}

public sealed class UpdateStatus
{
    public UpdateState State { get; set; } = UpdateState.Idle;
    public string? AvailableVersion { get; set; }
    public string? Message { get; set; }
}

public interface IUpdateService
{
    UpdateStatus Status { get; }
    event EventHandler<UpdateStatus>? StatusChanged;

    Task CheckForUpdatesAsync(CancellationToken ct = default);
    Task DownloadAndApplyAsync(CancellationToken ct = default);
}
