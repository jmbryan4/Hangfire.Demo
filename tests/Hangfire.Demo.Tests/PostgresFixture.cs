using Testcontainers.PostgreSql;
using Xunit;

namespace Hangfire.Demo.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder("postgres:18-alpine")
        .WithDatabase("hangfire_demo")
        .WithUsername("hangfire")
        .WithPassword("hangfire-demo-only")
        .Build();

    public string ConnectionString => Container.GetConnectionString();

    public Task InitializeAsync() => Container.StartAsync();

    public Task DisposeAsync() => Container.DisposeAsync().AsTask();
}
