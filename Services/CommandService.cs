using System.Diagnostics;
using KlaxTweaker.Models.Results;

namespace KlaxTweaker.Services;

public static class CommandService
{
    public static CommandResult Run(
        string fileName,
        string arguments,
        bool hidden = true)
    {
        try
        {
            using var process = new Process();

            process.StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = hidden
            };

            process.Start();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                var errorMessage = string.IsNullOrWhiteSpace(error)
                    ? $"Command failed with exit code {process.ExitCode}."
                    : error.Trim();

                return CommandResult.Failed(errorMessage, process.ExitCode);
            }

            return CommandResult.Successful(output.Trim(), process.ExitCode);
        }
        catch (Exception ex)
        {
            return CommandResult.Failed($"Command execution failed: {ex.Message}", -1, ex);
        }
    }

    public static async Task<CommandResult> RunAsync(
        string fileName,
        string arguments,
        bool hidden = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var process = new Process();

            process.StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = hidden
            };

            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

            await Task.WhenAll(outputTask, errorTask).ConfigureAwait(false);

            string output = await outputTask;
            string error = await errorTask;

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);

            if (process.ExitCode != 0)
            {
                var errorMessage = string.IsNullOrWhiteSpace(error)
                    ? $"Command failed with exit code {process.ExitCode}."
                    : error.Trim();

                return CommandResult.Failed(errorMessage, process.ExitCode);
            }

            return CommandResult.Successful(output.Trim(), process.ExitCode);
        }
        catch (OperationCanceledException)
        {
            return CommandResult.Failed("Command was cancelled.", -1);
        }
        catch (Exception ex)
        {
            return CommandResult.Failed($"Command execution failed: {ex.Message}", -1, ex);
        }
    }
}