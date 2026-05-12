using System.Diagnostics;
using System.IO;
using System.Xml.Linq;

namespace PromptNotesManager.Packager;

/// <summary>
/// Orchestrates a single build → pack → publish run. Stays free of any
/// secrets: <c>vpk</c> writes local files only, and <c>gh</c> uses the
/// developer's own login (gh auth login OR Git Credential Manager).
/// </summary>
public sealed class Pipeline
{
    public sealed record StepResult(int ExitCode, string Log);

    public string RepoRoot { get; }
    public string AppCsproj => Path.Combine(RepoRoot, "PromptNotesManager.App", "PromptNotesManager.App.csproj");
    public string ArtifactsRoot => Path.Combine(RepoRoot, "artifacts");
    public string PublishDir => Path.Combine(ArtifactsRoot, "publish");
    public string ReleasesDir => Path.Combine(ArtifactsRoot, "releases");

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
        return await RunAsync("vpk", args, RepoRoot, ct);
    }

    public async Task<StepResult> RunGhReleaseAsync(PackagerSettings s, string version, string notes, CancellationToken ct = default)
    {
        var notesFile = Path.Combine(ArtifactsRoot, $"release-notes-v{version}.md");
        await File.WriteAllTextAsync(notesFile, string.IsNullOrWhiteSpace(notes) ? $"Release v{version}" : notes, ct);

        var pattern = Path.Combine(ReleasesDir, "*");
        var args =
            $"release create v{version} \"{pattern}\" " +
            $"--repo {s.Owner}/{s.Repository} " +
            $"--title \"Prompt Notes Manager v{version}\" " +
            $"--notes-file \"{notesFile}\"";
        return await RunAsync("gh", args, RepoRoot, ct);
    }

    public async Task<StepResult> CheckToolsAsync(CancellationToken ct = default)
    {
        var dotnet = await RunAsync("dotnet", "--version", RepoRoot, ct);
        var vpk    = await RunAsync("vpk", "--help", RepoRoot, ct);
        var gh     = await RunAsync("gh", "--version", RepoRoot, ct);

        var ok = dotnet.ExitCode == 0 && vpk.ExitCode == 0 && gh.ExitCode == 0;
        return new StepResult(ok ? 0 : 1,
            "dotnet: " + (dotnet.ExitCode == 0 ? "OK" : "MISSING") + "\n" +
            "vpk:    " + (vpk.ExitCode == 0    ? "OK" : "MISSING — install via: dotnet tool install -g vpk") + "\n" +
            "gh:     " + (gh.ExitCode == 0     ? "OK" : "MISSING — install GitHub CLI from https://cli.github.com/"));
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
