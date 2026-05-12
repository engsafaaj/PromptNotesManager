namespace PromptNotesManager.Core.Interfaces;

public interface IStartupService
{
    bool IsRegistered();
    void Register(string executablePath);
    void Unregister();
}
