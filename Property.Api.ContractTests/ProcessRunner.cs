using System.Diagnostics;

public static class ProcessRunner
{
    public sealed record Result(int ExitCode, string StandardOutput, string StandardError, bool TimedOut);

    public static async Task<Result> RunAsync(
        string fileName,
        string arguments,
        string workingDirectory,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("A tool file name is required.", nameof(fileName));
        if (timeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(timeout), "Timeout must be positive.");

        ProcessStartInfo startInfo;
        try
        {
            startInfo = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                WorkingDirectory = workingDirectory,
            };
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to prepare process '{fileName}': {ex.Message}", ex);
        }

        if (cancellationToken.IsCancellationRequested)
            throw new OperationCanceledException($"Process '{fileName}' was cancelled by the caller before launch.", cancellationToken);

        using var process = new Process { StartInfo = startInfo };
        try
        {
            if (!process.Start())
                throw new InvalidOperationException($"Failed to start process '{fileName}'.");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException)
        {
            throw new InvalidOperationException($"Required tool '{fileName}' is not available: {ex.Message}", ex);
        }

        // Linked timeout source is created BEFORE drains so the pipe drains are also
        // bounded: a descendant that inherits stdout/stderr can keep the write end
        // open after the main process exits, so the deadline must cover drains too.
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(timeout);

        // Concurrent drain to avoid deadlock when a child fills a pipe buffer.
        var stdoutDrain = Task.Run(async () =>
        {
            using var reader = process.StandardOutput;
            return await reader.ReadToEndAsync(timeoutCts.Token).ConfigureAwait(false);
        });
        var stderrDrain = Task.Run(async () =>
        {
            using var reader = process.StandardError;
            return await reader.ReadToEndAsync(timeoutCts.Token).ConfigureAwait(false);
        });

        bool timedOut = false;
        bool callerCancelled = false;
        try
        {
            await process.WaitForExitAsync(timeoutCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            if (cancellationToken.IsCancellationRequested)
                callerCancelled = true;
            else
                timedOut = true;
        }

        if (callerCancelled)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* best effort */ }
            try { await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
            try { await stdoutDrain.ConfigureAwait(false); } catch { }
            try { await stderrDrain.ConfigureAwait(false); } catch { }
            throw new OperationCanceledException($"Process '{fileName}' was cancelled by the caller.", cancellationToken);
        }

        if (timedOut || process.HasExited == false)
        {
            timedOut = true;
            try { process.Kill(entireProcessTree: true); } catch { /* best effort */ }
            try { await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
        }

        string stdout = string.Empty;
        string stderr = string.Empty;
        try { stdout = await stdoutDrain.ConfigureAwait(false); }
        catch (OperationCanceledException)
        {
            if (cancellationToken.IsCancellationRequested) callerCancelled = true;
            else timedOut = true;
        }
        catch { /* best effort */ }
        try { stderr = await stderrDrain.ConfigureAwait(false); }
        catch (OperationCanceledException)
        {
            if (cancellationToken.IsCancellationRequested) callerCancelled = true;
            else timedOut = true;
        }
        catch { /* best effort */ }

        if (callerCancelled)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* best effort */ }
            try { await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
            try { await stdoutDrain.ConfigureAwait(false); } catch { }
            try { await stderrDrain.ConfigureAwait(false); } catch { }
            throw new OperationCanceledException($"Process '{fileName}' was cancelled by the caller.", cancellationToken);
        }

        if (timedOut)
            throw new TimeoutException($"Process '{fileName}' did not exit within {timeout}.");

        return new Result(process.ExitCode, stdout, stderr, false);
    }
}