using Hangfire;
using Hangfire.Dashboard;
using Hangfire.Demo.App;
using Hangfire.Demo.Jobs;
using Hangfire.PostgreSql;
using Npgsql;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Scheduler")
    ?? throw new InvalidOperationException("Connection string 'Scheduler' is not configured.");

builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
builder.Services.AddSingleton<IJobRunStore, JobRunStore>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.Scan(scan => scan
    .FromAssemblyOf<FireAndForgetJob>()
    .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Job", StringComparison.Ordinal)))
    .AsSelf()
    .WithTransientLifetime());

builder.Services.AddHangfire((provider, config) =>
{
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UsePostgreSqlStorage(
            options => options.UseNpgsqlConnection(connectionString),
            new PostgreSqlStorageOptions
            {
                QueuePollInterval = TimeSpan.FromSeconds(1)
            });
});
builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 8;
    options.SchedulePollingInterval = TimeSpan.FromSeconds(1);
});

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("Hangfire.Demo"))
    .WithTracing(tracing =>
    {
        tracing.AddHangfireInstrumentation();
        tracing.AddAspNetCoreInstrumentation();
        if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            tracing.AddOtlpExporter();
        }
    })
    .WithMetrics(metrics =>
    {
        if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            metrics.AddOtlpExporter();
        }
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<IJobRunStore>().EnsureSchemaAsync();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapJobEndpoints();
app.MapHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new DevelopmentDashboardFilter()]
});

app.Run();

public partial class Program;
