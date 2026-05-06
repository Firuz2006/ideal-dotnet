# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Single-project ASP.NET Core 9 Web API (`IdealChat/IdealChat.csproj`) — REST backend for a chat platform (DMs, group, AI-assisted), with replies, edits, and soft-delete. PostgreSQL via Npgsql + EF Core. Serilog for logging. Controller-based routing (not minimal APIs — see ADR-008).

There is no `.sln` file and no test project. The project lives directly under `IdealChat/`.

## Common Commands

Run from repo root:

```bash
# Run the API (listens on http://localhost:5059, ASPNETCORE_ENVIRONMENT=Development)
dotnet run --project IdealChat

# Build
dotnet build IdealChat

# EF Core migrations (project doubles as startup project)
dotnet ef migrations add <Name> --project IdealChat
dotnet ef migrations remove --project IdealChat
dotnet ef database update --project IdealChat
```

Migrations are auto-applied at startup via `db.Database.MigrateAsync()` in `Program.cs`. You don't need to run `database update` manually for normal `dotnet run` — only when reverting or generating SQL scripts.

Default DB connection (in `appsettings.json`): `Host=localhost;Database=ideal_chat;Username=postgres;Password=run3d`. Override with `appsettings.Development.local.json` (gitignored) or env vars.

## Architecture

```
HTTP Request
  → CorrelationIdMiddleware  (X-Correlation-Id propagation; pushes to Serilog LogContext)
  → UseSerilogRequestLogging
  → Controller               (Controllers/ — maps Result<T> via ResultExtensions)
  → Service                  (Services/ — returns Result<T>, never throws for expected failures)
  → AppDbContext             (Data/ — EF Core + AuditInterceptor for timestamps)
  → ProblemDetails or JSON   (RFC 9457 for all errors; GlobalExceptionHandler only catches unexpected)
```

Layer boundaries:
- `Common/` — `Result`, `Result<T>`, typed `Error` records (`NotFoundError`, `ConflictError`, `ForbiddenError`, `ValidationError`), `ResultExtensions`. Error type → HTTP status mapping lives in `ResultExtensions.ToProblemResult`.
- `Services/` — business logic. **Always return `Result<T>` for expected failures.** Don't throw `KeyNotFoundException` etc. for predictable outcomes.
- `Controllers/` — thin: call service, call `result.ToOkResult()` / `result.ToActionResult(...)`. No try/catch.
- `Data/Configurations/` — Fluent API per entity (auto-loaded via `ApplyConfigurationsFromAssembly`).
- `Logging/LogMessages.cs` — **all** structured log calls go through `[LoggerMessage]` source-generated extensions. No `logger.LogInformation($"...")` interpolation.

## Key Patterns (do not reinvent)

- **Result pattern, not exceptions, for expected failures.** "User not found", "already a participant", etc. → `Result.Failure(new NotFoundError(...))`. Exceptions only for genuine bugs / infrastructure crashes (caught by `GlobalExceptionHandler`).
- **Single `IExceptionHandler`.** Don't add per-exception-type handlers — that approach was rejected (ADR-001).
- **Serilog `AddSerilog()` (DI-aware), two-stage bootstrap.** Don't switch to `builder.Host.UseSerilog()` (older API, rejected in ADR-003). Bootstrap logger captures errors before DI is built.
- **Audit timestamps via `AuditInterceptor` + `TimeProvider`.** Don't set `CreatedAt`/`SentAt`/`JoinedAt`/`EditedAt` manually in services. `TimeProvider.System` is registered as singleton; tests can substitute `FakeTimeProvider`.
- **Read queries: project with `.Select()`, not `.Include()`** (ADR-006). See `ConversationService.GetByIdAsync` for the pattern. Use `.AsSplitQuery()` when projecting collections.
- **Soft-delete on `Message`.** Global query filter (`HasQueryFilter(m => !m.IsDeleted)`) excludes deleted rows automatically — do **not** add `!m.IsDeleted` to queries; use `IgnoreQueryFilters()` if you really need them.
- **Enums stored as strings** (`HasConversion<string>()`). Renaming an enum value is a breaking schema change — emit a data migration.

## Gotchas

- `ConversationParticipant` has a composite PK (`ConversationId`, `UserId`). `FindAsync` won't accept it cleanly — use `FirstOrDefaultAsync(cp => cp.ConversationId == ... && cp.UserId == ...)`.
- `User → Conversation.CreatedBy` and `User → Message.Sender` use `DeleteBehavior.Restrict`. Deleting a user that owns/sent rows will fail at the DB. Reassign or cascade manually.
- Soft-deleting a message replaces its content — original content is not recoverable.
- `MarkAsReadAsync` in `ConversationService` uses `DateTime.UtcNow` directly (not `TimeProvider`) — if you touch it, switch to the injected `TimeProvider` to stay consistent with the audit pattern.

## Conventions

- Nullable reference types are enabled — treat warnings as errors.
- Records for immutable data (DTOs, `Error`); classes for services and entities.
- Controller-based routing (per ADR-008). Don't migrate to minimal APIs.
- All errors go out as `ProblemDetails` (RFC 9457). No custom error JSON shapes.
- Every request must carry / receive `X-Correlation-Id`.

## Reference Docs

`agent_docs/` contains canonical design records — keep in sync after architectural changes:
- `product.md` — what/who/why
- `architecture.md` — request flow, layers, DB shape
- `decisions.md` — ADRs (append new entries; don't rewrite history)
- `constraints.md` — invariants and known gotchas
