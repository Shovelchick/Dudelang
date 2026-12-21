using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Dudelang.Tests;

/// <summary>
/// Runs the real command line in a child process, for probes that could end the process they run in: a stack
/// overflow can't be caught, so only a separate process can show that it doesn't happen.
/// </summary>
internal static class CliProcess
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(2);

    /// <summary>The CLI assembly, copied next to the tests because the test project references it.</summary>
    private static string CliPath => Path.Combine(AppContext.BaseDirectory, "Dudelang.Cli.dll");

    /// <summary>
    /// The <c>dotnet</c> host that runs the tests: the one <c>dotnet test</c> names, else the one that owns the running
    /// runtime, else whichever is on the path.
    /// </summary>
    private static string DotnetHost
    {
        get
        {
            var named = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");
            if (!string.IsNullOrEmpty(named) && File.Exists(named))
            {
                return named;
            }

            // The runtime lives in <root>/shared/Microsoft.NETCore.App/<version>/.
            var root = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
            var host = Path.Combine(root, OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");
            return File.Exists(host) ? host : "dotnet";
        }
    }

    /// <summary>Runs <c>dudelang</c> with <paramref name="args"/>, feeding it <paramref name="stdin"/>.</summary>
    /// <returns>The exit code and everything written to stdout and stderr, with <c>\n</c> line breaks.</returns>
    public static (int Code, string Out, string Err) Run(string stdin, params string[] args)
    {
        var start = new ProcessStartInfo(DotnetHost)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
        };
        start.ArgumentList.Add(CliPath);
        foreach (var arg in args)
        {
            start.ArgumentList.Add(arg);
        }

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        process.StandardInput.Write(stdin);
        process.StandardInput.Close();

        if (!process.WaitForExit(Timeout))
        {
            process.Kill(entireProcessTree: true);
            Assert.Fail($"dudelang {string.Join(' ', args)} was still running after {Timeout.TotalMinutes} minutes.");
        }

        process.WaitForExit();
        return (process.ExitCode, Normalize(output.Result), Normalize(error.Result));
    }

    private static string Normalize(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
