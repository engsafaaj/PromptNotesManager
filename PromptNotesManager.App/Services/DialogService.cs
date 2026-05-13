using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Services;

public sealed class DialogService : IDialogService
{
    public event EventHandler<DialogShowEventArgs>? DialogRequested;

    public Task<bool> ShowAsync(DialogRequest request)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var args = new DialogShowEventArgs(request, tcs);
        if (DialogRequested is null)
        {
            // No host wired up — treat as cancelled to avoid blocking forever.
            tcs.TrySetResult(false);
            return tcs.Task;
        }
        DialogRequested.Invoke(this, args);
        return tcs.Task;
    }
}
