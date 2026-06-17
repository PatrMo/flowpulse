# FlowPulse

A backend workflow automation engine I built to practice Clean Architecture, CQRS, and DDD in a real, runnable .NET project, not a toy CRUD app. FlowPulse lets you define multi-step automations ("when X happens, wait, then notify") and watches them execute in the background with retries, failure tracking, and live notifications pushed over WebSockets.

Think of it as a small Zapier-style engine: define a workflow, trigger it, and FlowPulse runs each step (email, Slack, webhook, wait) in order, persisting the execution history along the way.

## Why I built it

I wanted something that exercised the patterns I'd normally only see split across separate tutorials: a real CQRS pipeline with MediatR, domain events dispatched from inside `SaveChangesAsync`, a background worker pulling off an in-memory channel, and architecture rules enforced by tests rather than code review. Building it end-to-end with Docker, CI, migrations included was the point.

## What it does

- Define a **Workflow** as an ordered list of steps (send email, send Slack message, hit a webhook, wait, log)
- **Trigger** a workflow manually and it runs asynchronously in the background
- Steps with a delay (e.g. "wait 24 hours") don't block - the executor schedules and resumes them
- Failed steps **retry automatically** with exponential backoff (1s → 4s → 16s), up to 3 attempts
- Every execution is recorded: status, current step, error message, retry count, timestamps
- Notifications are pushed to connected clients in real time over **SignalR**, grouped per user
- A `/health` endpoint checks DB connectivity for container orchestration

## Architecture

Strict Clean Architecture, four layers, dependency rule enforced by `FlowPulse.Architecture.Tests` (NetArchTest) so it can't quietly rot:

```
Domain (innermost) → Application → Infrastructure → API (outermost)
```

- **Domain** - pure C#, zero NuGet packages. `Workflow` is the aggregate root; it owns its steps and raises domain events (`WorkflowTriggeredEvent`, `StepCompletedEvent`, `StepFailedEvent`).
- **Application** - CQRS via MediatR. Every command/query goes through a pipeline: `ValidationBehavior` (FluentValidation) runs first, `LoggingBehavior` wraps it with structured timing logs.
- **Infrastructure** - EF Core (SQL Server in prod, SQLite for local dev without Docker), the background executor, and the notification channels (`EmailChannel`, `SlackChannel`, `WebhookChannel`) behind a shared `INotificationChannel` strategy interface.
- **API** - thin controllers that just call `mediator.Send(...)`, a SignalR hub, and global exception-handling middleware that maps domain exceptions to RFC 7807 `ProblemDetails`.

The background executor (`WorkflowExecutor`) is a `BackgroundService` reading execution IDs off a `Channel<Guid>` - no external job queue needed for this scale.

## Tech stack

| | |
|---|---|
| Runtime | ASP.NET Core 8 / C# 12 |
| Data | EF Core, SQL Server (Docker) / SQLite (local fallback) |
| CQRS | MediatR + FluentValidation |
| Real-time | SignalR |
| Logging | Serilog (console + rolling file) |
| Testing | xUnit, Moq, FluentAssertions, NetArchTest |
| Ops | Docker, docker-compose, GitHub Actions |

## Project layout

```
src/
  FlowPulse.Domain/          entities, value objects, domain events, enums
  FlowPulse.Application/     commands, queries, handlers, validators, DTOs
  FlowPulse.Infrastructure/  EF Core, migrations, background jobs, notification channels
  FlowPulse.API/              controllers, SignalR hub, middleware, Program.cs
tests/
  FlowPulse.Domain.Tests/
  FlowPulse.Application.Tests/
  FlowPulse.API.Tests/        integration tests via WebApplicationFactory + SignalR client
  FlowPulse.Architecture.Tests/  enforces the dependency rule above
```

## Running it

**Docker (recommended - spins up SQL Server too):**

```bash
docker-compose up --build
```

API comes up on `http://localhost:5000`, Swagger at `/swagger`.

**Locally without Docker:**

```bash
dotnet run --project src/FlowPulse.API
```

Defaults to SQLite (`DatabaseProvider: Sqlite` in `appsettings.json`), no external dependencies needed. EF Core migrations run automatically on startup.

## API surface

| Method | Path | What |
|---|---|---|
| `GET` | `/api/workflows` | List workflows (paginated) |
| `GET` | `/api/workflows/{id}` | Get one, with steps |
| `POST` | `/api/workflows` | Create |
| `PUT` | `/api/workflows/{id}` | Update |
| `DELETE` | `/api/workflows/{id}` | Delete |
| `POST` | `/api/workflows/{id}/trigger` | Run it |
| `GET` | `/api/executions?workflowId={id}` | Execution history |
| `GET` | `/api/notifications?userId={id}` | User's notifications |
| `PUT` | `/api/notifications/{id}/read` | Mark read |

Connect to `/hubs/notifications` over SignalR and join a user's group to get `ReceiveNotification` events live as workflows execute.

### Example: create and trigger a workflow

```json
POST /api/workflows
{
  "name": "New Lead Follow-Up",
  "triggerType": "Manual",
  "steps": [
    { "order": 1, "actionType": "SendEmail", "configuration": { "to": "{{lead.email}}" }, "delayMinutes": 0 },
    { "order": 2, "actionType": "Wait", "configuration": {}, "delayMinutes": 1440 },
    { "order": 3, "actionType": "SendSlack", "configuration": { "webhookUrl": "..." }, "delayMinutes": 0 }
  ]
}
```

`POST /api/workflows/{id}/trigger` queues a `WorkflowExecution` and the background executor takes it from there.

## Testing

```bash
dotnet test
```

41 tests across all four layers: domain rules, handler behavior (mocked repos), full HTTP round-trips against an in-memory DB, a live SignalR connection, and the architecture rules that keep the layering honest. Solution builds with zero warnings.


## Documentation

Swagger UI is the live API documentation, auto-generated from controllers.

1. Run the API: `cd flowpulse/src/FlowPulse.API && dotnet run` (or `docker-compose up`)
2. Open: `http://localhost:5000/swagger` (or whichever port docker-compose maps, e.g. `5000:8080`)
3. Browse all endpoints, request/response schemas, and use "Try it out" to call them directly.

Other docs:
- **This README** - architecture, build phases, sample requests, full project structure.
- **`src/FlowPulse.API/FlowPulse.API.http`** - REST Client-style sample requests, runnable in VS Code with the REST Client extension.

There is no separate hosted docs site; Swagger + this README are the source of truth.


## What I'd add next

- A real scheduler for `CronExpression`-based triggers (currently only `Manual` triggering is wired up end-to-end)
- Auth: there's no user/identity layer yet, `userId` is passed as a plain string
- A minimal frontend to actually watch notifications arrive instead of using a SignalR test client