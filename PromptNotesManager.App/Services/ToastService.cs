using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Services;

public sealed class ToastService : IToastService
{
    private static readonly TimeSpan DefaultDuration = TimeSpan.FromSeconds(2);

    public event EventHandler<ToastMessage>? ToastRequested;

    public void Show(string message, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(message)) return;
        ToastRequested?.Invoke(this, new ToastMessage(message, duration ?? DefaultDuration));
    }
}
