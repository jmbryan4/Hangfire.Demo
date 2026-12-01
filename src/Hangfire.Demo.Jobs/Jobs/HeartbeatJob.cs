using Hangfire;
using Hangfire.Server;

namespace Hangfire.Demo.Jobs;

public sealed class HeartbeatJob(IJobRunStore store)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task Run(string name, PerformContext context)
    {
        var id = $"{name}:{context.BackgroundJob.Id}";
        await store.BeginAttemptAsync(id, "Heartbeat");
        await store.MarkSucceededAsync(id);
    }
}
