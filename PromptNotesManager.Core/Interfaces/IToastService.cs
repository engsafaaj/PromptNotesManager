namespace PromptNotesManager.Core.Interfaces;

public interface IToastService
{
    event EventHandler<ToastMessage>? ToastRequested;
    void Show(string message, TimeSpan? duration = null);
}

public sealed record ToastMessage(string Message, TimeSpan Duration);
