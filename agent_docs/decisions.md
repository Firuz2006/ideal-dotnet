# IdealChat — Architecture Decision Records

## ADR-001: GlobalExceptionHandler for unexpected errors only
**Decision:** Single `IExceptionHandler` catches truly unexpected exceptions.
**Why:** Expected failures (not found, conflict, forbidden) handled by Result pattern. Exception handlers reserved for crashes.
**Rejected:** One handler per exception type (previous approach — too many classes for predictable outcomes).

## ADR-002: Result pattern for expected failures
**Decision:** Services return `Result<T>` with typed `Error` records. Controllers map via `ResultExtensions`.
**Why:** Exceptions are for exceptional conditions. "User not found" is expected, not exceptional. Result pattern makes control flow explicit, avoids hidden throw/catch overhead.
**Rejected:** Throwing custom exceptions + catching in IExceptionHandlers (previous approach).

## ADR-003: Serilog with AddSerilog() and two-stage bootstrap
**Decision:** `builder.Services.AddSerilog()` (modern API) with `ReadFrom.Services()`. Destructuring limits.
**Why:** DI-aware logging, captures startup errors via bootstrap logger, prevents memory issues from large object destructuring.
**Rejected:** `builder.Host.UseSerilog()` (older API, no DI service reading).

## ADR-004: Soft-delete for messages with global query filter
**Decision:** Messages soft-deleted (IsDeleted=true). Global query filter on `Message` excludes deleted rows.
**Why:** Preserves reply chains. Filter removes manual `!m.IsDeleted` from every query.
**Rejected:** Hard-delete with cascade, archive table, manual filtering.

## ADR-005: AuditInterceptor with TimeProvider
**Decision:** `SaveChangesInterceptor` sets creation timestamps. Uses `TimeProvider` (testable).
**Why:** Centralized audit logic, no manual `DateTime.UtcNow` on entity creation. `TimeProvider` enables unit testing with `FakeTimeProvider`.
**Rejected:** SQL defaults (`now()`), manual timestamps in services.

## ADR-006: EF Core projections over Include
**Decision:** Read queries use `.Select()` to project into DTOs. Avoid `.Include()` for read-only operations.
**Why:** Only loads needed columns, prevents over-fetching, avoids N+1 issues.
**Rejected:** Loading full entities then mapping in-memory.

## ADR-007: Enums as strings in PostgreSQL
**Decision:** Store ConversationType, MessageType, ParticipantRole as string columns.
**Why:** Readable in raw SQL queries, no magic integers, self-documenting data.
**Rejected:** Integer storage, PostgreSQL native enums.

## ADR-008: Controllers over minimal APIs
**Decision:** Use controller-based routing.
**Why:** User requirement. Better organization for multi-entity APIs with nested routes.
**Rejected:** Minimal APIs.
