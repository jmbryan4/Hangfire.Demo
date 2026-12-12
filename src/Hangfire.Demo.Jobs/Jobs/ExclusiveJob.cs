using Hangfire;

namespace Hangfire.Demo.Jobs;

public sealed class ExclusiveJob(IJobRunStore store)
{
    [AutomaticRetry(Attempts = 0)]
    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    public async Task Run(string id)
    {
        var started = DateTimeOffset.UtcNow;
        await store.RecordIntervalStartAsync(id, "Exclusive", started);
        await store.BeginAttemptAsync(id, "Exclusive");
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
            await store.MarkSucceededAsync(id);
        }
        finally
        {
            await store.RecordIntervalEndAsync(id, DateTimeOffset.UtcNow);
        }
    }
}
