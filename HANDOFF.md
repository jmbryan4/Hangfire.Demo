# Handoff

## Done
- Rewrote the 2020 `netcoreapp3.1` / Hangfire 1.7 demo on .NET 10, Hangfire 1.8.25, and Hangfire.PostgreSql 1.21.1 (no Pro packages).
- 2020 snapshot is on `legacy/netcoreapp3.1`.
- Feature matrix tests use Testcontainers PostgreSQL.

## Next
- Written comparison against Quartz.Demo after both PRs are green (separate step; no benchmark in this pass).

## Failing tests
- None at the time of the last local `dotnet test -c Release` run.
