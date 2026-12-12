using Hangfire;
using Hangfire.Demo.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace Hangfire.Demo.App;

public static class JobEndpoints
{
    public static void MapJobEndpoints(this WebApplication app)
    {
        var jobs = app.MapGroup("/jobs");

        jobs.MapPost("/fire-and-forget", (JobRequest request, IBackgroundJobClient backgroundJobs) =>
        {
            var jobId = backgroundJobs.Enqueue<FireAndForgetJob>(job => job.Run(request.Id));
            return Results.Accepted(value: new { request.Id, jobId });
        });

        jobs.MapPost("/delayed", (JobRequest request, [FromQuery] int delaySeconds, IBackgroundJobClient backgroundJobs) =>
        {
            if (delaySeconds < 0)
            {
                return Results.BadRequest("delaySeconds must be zero or greater.");
            }

            var jobId = backgroundJobs.Schedule<DelayedJob>(
                job => job.Run(request.Id),
                TimeSpan.FromSeconds(delaySeconds));
            return Results.Accepted(value: new { request.Id, jobId });
        });

        jobs.MapPut("/recurring", (RecurringRequest request, IRecurringJobManager recurringJobs) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Name is required.");
            }

            var cron = string.IsNullOrWhiteSpace(request.Cron)
                ? Cron.Minutely()
                : request.Cron;
            recurringJobs.AddOrUpdate<HeartbeatJob>(
                request.Name,
                job => job.Run(request.Name, null!),
                cron);
            return Results.Ok(new { request.Name, cron });
        });

        jobs.MapPost("/retry", (JobRequest request, IBackgroundJobClient backgroundJobs) =>
        {
            var jobId = backgroundJobs.Enqueue<RetryJob>(job => job.Run(request.Id));
            return Results.Accepted(value: new { request.Id, jobId });
        });

        jobs.MapPost("/exclusive", (JobRequest request, IBackgroundJobClient backgroundJobs) =>
        {
            var jobId = backgroundJobs.Enqueue<ExclusiveJob>(job => job.Run(request.Id));
            return Results.Accepted(value: new { request.Id, jobId });
        });

        jobs.MapPost("/continuation", (ContinuationRequest request, IBackgroundJobClient backgroundJobs) =>
        {
            var parentId = backgroundJobs.Enqueue<ContinuationParentJob>(job => job.Run(request.ParentId));
            var childId = backgroundJobs.ContinueJobWith<ContinuationChildJob>(
                parentId,
                job => job.Run(request.ChildId));
            return Results.Accepted(value: new { parent = parentId, child = childId });
        });
    }
}

public sealed class RecurringRequest
{
    public required string Name { get; init; }
    public string? Cron { get; init; }
    public int? IntervalSeconds { get; init; }
}

public sealed class ContinuationRequest
{
    public required string ParentId { get; init; }
    public required string ChildId { get; init; }
}
