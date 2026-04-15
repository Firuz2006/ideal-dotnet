# IdealChat — Architecture

## Request Flow
```
HTTP Request
  → CorrelationIdMiddleware (assigns/propagates X-Correlation-Id)
  → Serilog RequestLogging (enriched with host, user-agent)
  → GlobalExceptionHandler (catch-all for unexpected exceptions only)
  → Controller (maps Result<T> → HTTP response via ResultExtensions)
  → Service (returns Result<T> — no exceptions for expected failures)
  → AppDbContext + AuditInterceptor (EF Core + PostgreSQL)
  → Response (JSON / ProblemDetails on error)
```

## Layers
- **Controllers** (`Controllers/`) — HTTP routing, maps `Result<T>` to `ActionResult<T>`
- **Services** (`Services/`) — Business logic, returns `Result<T>` for all outcomes
- **Common** (`Common/`) — `Result`, `Result<T>`, typed `Error` records, `ResultExtensions`
- **Data** (`Data/`) — EF Core DbContext, Fluent API configs, `AuditInterceptor`
- **Entities** (`Entities/`) — Database entities
- **DTOs** (`DTOs/`) — Request/Response records per feature area
- **Exceptions** (`Exceptions/`) — Only `GlobalExceptionHandler` for unexpected crashes
- **Middleware** (`Middleware/`) — Correlation ID propagation
- **Logging** (`Logging/`) — `[LoggerMessage]` source-generated log methods

## Error Handling Strategy
- **Expected failures** (not found, conflict, forbidden) → `Result.Failure(new XError(...))`
- **Unexpected failures** (DB down, null ref) → propagate to `GlobalExceptionHandler`
- **All errors** → ProblemDetails (RFC 9457)

## Database
PostgreSQL via Npgsql. 4 tables: Users, Conversations, ConversationParticipants (composite PK), Messages.
Enums stored as strings. Timestamps managed by `AuditInterceptor` via `TimeProvider`.
Global query filter on Messages excludes soft-deleted rows.

## Key Design Decisions
- Result pattern over exceptions for expected failures (ADR-002 from dotnet-claude-kit)
- `AuditInterceptor` with `TimeProvider` for creation timestamps (testable)
- Global query filter on `Message.IsDeleted` — no manual `!m.IsDeleted` in queries
- EF Core projections (`.Select()`) over `.Include()` for read queries
- `AddSerilog()` over `UseSerilog()` — modern API with DI + `ReadFrom.Services`
- Destructuring limits on Serilog to prevent memory issues
