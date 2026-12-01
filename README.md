# Hangfire.Demo

A .NET 11 rewrite of the 2020 Hangfire scheduler demo. It uses Hangfire 1.8.25, Hangfire.PostgreSql 1.21.1 (no Pro packages), the official dashboard, Dapper for job side effects, and OpenTelemetry.

The 2020 `netcoreapp3.1` snapshot is on the `legacy/netcoreapp3.1` branch.

## Run locally

```bash
docker compose up --build
```

The API listens on `http://localhost:5081`. The dashboard is at `/hangfire` (open in Development). `GET /health` reports process health.

Set `OTEL_EXPORTER_OTLP_ENDPOINT` if you want traces exported to a collector. Hangfire tracing uses `OpenTelemetry.Instrumentation.Hangfire` 1.21.0-beta.1.

## Tests

```bash
dotnet test Hangfire.Demo.slnx -c Release
```

Tests start their own PostgreSQL container with Testcontainers. Docker must be available. The recurring-job test waits up to two minutes because Hangfire OSS cron is minute-level.

## HTTP API

- `POST /jobs/fire-and-forget` `{ "id": "..." }`
- `POST /jobs/delayed?delaySeconds=2` `{ "id": "..." }`
- `PUT /jobs/recurring` `{ "name": "heartbeat", "cron": "* * * * *" }`
- `POST /jobs/retry` `{ "id": "..." }` (fails twice, succeeds on the third attempt)
- `POST /jobs/exclusive` `{ "id": "..." }`
- `POST /jobs/continuation` `{ "parentId": "...", "childId": "..." }` (use a parent id containing `fail` to show the child is not released on failure)
