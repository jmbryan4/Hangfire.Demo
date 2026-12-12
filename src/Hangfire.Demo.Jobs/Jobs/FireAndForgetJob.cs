using Hangfire;

namespace Hangfire.Demo.Jobs;

public sealed class FireAndForgetJob(IJobRunStore store)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task Run(string id)
    {
        if (!await store.TryClaimAsync(id, "FireAndForget"))
        {
            return;
        }

        await store.BeginAttemptAsync(id, "FireAndForget");
        await store.MarkSucceededAsync(id);
    }
}
