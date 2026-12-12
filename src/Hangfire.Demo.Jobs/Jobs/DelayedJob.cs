using Hangfire;

namespace Hangfire.Demo.Jobs;

public sealed class DelayedJob(IJobRunStore store)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task Run(string id)
    {
        if (!await store.TryClaimAsync(id, "Delayed"))
        {
            return;
        }

        await store.BeginAttemptAsync(id, "Delayed");
        await store.MarkSucceededAsync(id);
    }
}
