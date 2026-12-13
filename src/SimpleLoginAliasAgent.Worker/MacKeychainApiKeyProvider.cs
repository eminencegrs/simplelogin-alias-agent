using System.Diagnostics;

namespace SimpleLoginAliasAgent.Worker;

public sealed class MacKeychainApiKeyProvider
{
    public async static Task<string> GetApiKeyAsync(CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "/usr/bin/security",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add("find-generic-password");
        startInfo.ArgumentList.Add("-s");
        startInfo.ArgumentList.Add("SimpleLoginAliasAgent");
        startInfo.ArgumentList.Add("-a");
        startInfo.ArgumentList.Add("SimpleLoginApiKey");
        startInfo.ArgumentList.Add("-w");

        using var process = new Process { StartInfo = startInfo };

        process.Start();

        var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        var apiKey = (await stdoutTask).Trim();
        var error = (await stderrTask).Trim();

        if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException($"Could not read the SimpleLogin API key from Keychain. {error}");
        }

        return apiKey;
    }
}
