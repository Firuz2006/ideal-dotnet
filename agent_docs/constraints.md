# IdealChat — Constraints

## Must Never Change
- ProblemDetails (RFC 9457) as the only error response format — no custom JSON error objects
- IExceptionHandler pattern — no try/catch in controllers, no giant middleware
- Serilog as the only logger — built-in logging not used
- Correlation ID on every request — required for distributed tracing
- LoggerMessage source generator for all structured log calls — no string interpolation

## Known Gotchas
- ConversationParticipant has composite PK — `FindAsync` won't work, use `FirstOrDefaultAsync`
- Message soft-delete replaces content — original content is not recoverable
- `DeleteBehavior.Restrict` on User→Conversation (CreatedBy) — deleting a user who created conversations will fail. Must reassign or cascade manually.
- `DeleteBehavior.Restrict` on User→Message (Sender) — same as above for messages
- Enums stored as strings in DB — migrations needed if enum values are renamed
