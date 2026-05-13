using System.Diagnostics;
using System.IO;
using System.Xml.Linq;

namespace PromptNotesManager.Packager;

/// <summary>
/// Orchestrates a single build → Velopack pack run. All output is local —
/// no GitHub credentials or network calls.
/// </summary>
public sealed class Pipeline
{
    public sealed record StepResult(int ExitCode, string Log);

    public string RepoRoot { get; }
    public string AppCsproj => Path.Combine(RepoRoot, "PromptNotesManager.App", "PromptNotesManager.App.csproj");
    public string AppIcon => Path.Combine(RepoRoot, "PromptNotesManager.App", "Assets", "Logo.ico");
    public string ArtifactsRoot => Path.Combine(RepoRoot, "artifacts");
    public string PublishDir => Path.Combine(ArtifactsRoot, "publish");
    public string ReleasesDir => Path.Combine(ArtifactsRoot, "releases");

    /// <summary>
    /// Wipe a previous build's output so stale files never end up in the new
    /// Velopack package. We only touch our own artifacts/* subdirectories.
    /// </summary>
    public void CleanArtifacts()
    {
        foreach (var dir in new[] { PublishDir, ReleasesDir })
        {
            if (!Directory.Exists(dir)) continue;
            var di = new DirectoryInfo(dir);
            foreach (var file in di.EnumerateFiles())
            {
                try { file.Delete(); }
                catch (Exception ex) { OnLine?.Invoke($"  ! could not delete {file.Name}: {ex.Message}"); }
            }
            foreach (var sub in di.EnumerateDirectories())
            {
                try { sub.Delete(recursive: true); }
                catch (Exception ex) { OnLine?.Invoke($"  ! could not delete {sub.Name}/: {ex.Message}"); }
            }
            OnLine?.Invoke($"  cleaned {dir}");
        }
    }

    public Action<string>? OnLine;

    public Pipeline(string repoRoot)
    {
        RepoRoot = repoRoot;
    }

    public string ReadCurrentVersion()
    {
        try
        {
            var doc = XDocument.Load(AppCsproj);
            var v = doc.Root?.Element("PropertyGroup")?.Element("Version")?.Value;
            if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
        }
        catch { /* fall through */ }
        return "0.1.0";
    }

    public void WriteVersion(string version)
    {
        var doc = XDocument.Load(AppCsproj);
        var versionElement = doc.Root?.Elements("PropertyGroup")
            .SelectMany(p => p.Elements("Version"))
            .FirstOrDefault();
        if (versionElement is null) throw new InvalidOperationException("No <Version> in App csproj.");
        versionElement.Value = version;
        doc.Save(AppCsproj);
    }

    public async Task<StepResult> RunPublishAsync(PackagerSettings s, CancellationToken ct = default)
    {
        Directory.CreateDirectory(PublishDir);
        // -p:PublishSingleFile=false because Velopack prefers a full folder
        // of files; --self-contained=true so end users don't need .NET 8.
        return await RunAsync("dotnet",
            $"publish \"{AppCsproj}\" -c {s.Configuration} -r {s.Runtime} --self-contained true -o \"{PublishDir}\"",
            RepoRoot, ct);
    }

    public async Task<StepResult> RunPackAsync(PackagerSettings s, string version, CancellationToken ct = default)
    {
        Directory.CreateDirectory(ReleasesDir);
        var args =
            $"pack -u {s.PackageId} " +
            $"-v {version} " +
            $"-p \"{PublishDir}\" " +
            $"-e PromptNotesManager.App.exe " +
            $"-o \"{ReleasesDir}\" " +
            $"--channel {s.Channel}";
        if (File.Exists(AppIcon))
            args += $" -i \"{AppIcon}\"";
        return await RunAsync("vpk", args, RepoRoot, ct);
    }

    public IEnumerable<FileInfo> EnumerateReleaseAssets()
    {
        if (!Directory.Exists(ReleasesDir)) yield break;
        foreach (var f in new DirectoryInfo(ReleasesDir).EnumerateFiles())
            yield return f;
    }

    private async Task<StepResult> RunAsync(string fileName, string arguments, string workingDir, CancellationToken ct)
    {
        OnLine?.Invoke($"> {fileName} {arguments}");

        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDir,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding  = System.Text.Encoding.UTF8
        };

        var output = new System.Text.StringBuilder();
        Process? process = null;
        try
        {
            process = Process.Start(psi);
        }
        catch (Exception ex)
        {
            var msg = $"Failed to start '{fileName}': {ex.Message}";
            OnLine?.Invoke(msg);
            return new StepResult(127, msg);
        }
        if (process is null) return new StepResult(127, $"Failed to start '{fileName}'");

        process.OutputDataReceived += (_, ev) =>
        {
            if (ev.Data is null) return;
            OnLine?.Invoke(ev.Data);
            output.AppendLine(ev.Data);
        };
        process.ErrorDataReceived += (_, ev) =>
        {
            if (ev.Data is null) return;
            OnLine?.Invoke(ev.Data);
            output.AppendLine(ev.Data);
        };

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(ct);
        return new StepResult(process.ExitCode, output.ToString());
    }
}
