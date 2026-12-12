using Hangfire;

namespace Hangfire.Demo.Jobs;

public sealed class RetryJob(IJobRunStore store)
{
    // Attempts is retries after the first failure: 2 retries + first try = 3 executions.
    [AutomaticRetry(Attempts = 2, DelaysInSeconds = [1, 1], OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    public async Task Run(string id)
    {
        var attempt = await store.BeginAttemptAsync(id, "Retry");
        if (attempt < 3)
        {
            await store.MarkFailedAsync(id, $"simulated failure on attempt {attempt}");
            throw new InvalidOperationException($"simulated failure on attempt {attempt}");
        }

        await store.MarkSucceededAsync(id);
    }
}
