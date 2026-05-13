namespace PromptNotesManager.Core.Interfaces;

public enum DialogKind
{
    Info,
    Warning,
    Error,
    Confirm
}

public sealed class DialogRequest
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string PrimaryButton { get; init; } = "OK";
    public string? SecondaryButton { get; init; }
    public DialogKind Kind { get; init; } = DialogKind.Info;
    public bool IsDestructive { get; init; }
}

public interface IDialogService
{
    Task<bool> ShowAsync(DialogRequest request);
    event EventHandler<DialogShowEventArgs>? DialogRequested;
}

public sealed class DialogShowEventArgs : EventArgs
{
    public DialogRequest Request { get; }
    public TaskCompletionSource<bool> Completion { get; }
    public DialogShowEventArgs(DialogRequest request, TaskCompletionSource<bool> completion)
    {
        Request = request;
        Completion = completion;
    }
}
