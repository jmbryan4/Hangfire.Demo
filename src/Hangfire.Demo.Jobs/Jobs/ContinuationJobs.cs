using Hangfire;

namespace Hangfire.Demo.Jobs;

public sealed class ContinuationParentJob(IJobRunStore store)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task Run(string id)
    {
        await store.BeginAttemptAsync(id, "ContinuationParent");
        if (id.Contains("fail", StringComparison.OrdinalIgnoreCase))
        {
            await store.MarkFailedAsync(id, "parent failed");
            throw new InvalidOperationException("parent failed");
        }

        await store.MarkSucceededAsync(id);
    }
}

public sealed class ContinuationChildJob(IJobRunStore store)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task Run(string id)
    {
        await store.BeginAttemptAsync(id, "ContinuationChild");
        await store.MarkSucceededAsync(id);
    }
}
