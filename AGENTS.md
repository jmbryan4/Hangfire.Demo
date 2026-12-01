# Hangfire.Demo

.NET 10 demo of Hangfire 1.8.25 with Hangfire.PostgreSql 1.21.1 (no Hangfire Pro packages), the official dashboard, and OpenTelemetry.

- Jobs write side effects to `demo_job_runs` through Dapper (`Hangfire.Demo.Jobs`).
- The host is a Minimal API plus a hosted Hangfire server (`Hangfire.Demo.App`).
- Feature proofs live in `tests/Hangfire.Demo.Tests` and use Testcontainers PostgreSQL.
- Do not add Hangfire Pro, Pro.Redis, or other paid packages. Do not weaken tests.
